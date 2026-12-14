"""Generate crisp, seamless PBR detail sets (Albedo tint mask, Normal, AO) for creatures, player gear and foliage.

Albedo maps are near-neutral tint masks (mean ~0.8) that multiply the palette _BaseColor, so hue stays
palette-driven while the surface gets terrain-grade grain, pores, cracks and scratches.
Run:  python Tools/make_organic_pbr.py   then in Unity: ALS > Art > Upgrade PBR Materials & URP
"""
import os
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

OUT_DIR = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "Assets", "Textures", "PBR"))
SIZE = 1024


def value_noise(freq_x, freq_y, seed):
    rng = np.random.default_rng(seed)
    grid = rng.random((freq_y, freq_x), dtype=np.float32)
    xs = np.linspace(0, freq_x, SIZE, endpoint=False, dtype=np.float32)
    ys = np.linspace(0, freq_y, SIZE, endpoint=False, dtype=np.float32)
    xi = np.floor(xs).astype(np.int32)
    yi = np.floor(ys).astype(np.int32)
    u = xs - xi
    v = ys - yi
    u = u * u * (3.0 - 2.0 * u)
    v = v * v * (3.0 - 2.0 * v)
    c00 = grid[np.ix_(yi % freq_y, xi % freq_x)]
    c10 = grid[np.ix_(yi % freq_y, (xi + 1) % freq_x)]
    c01 = grid[np.ix_((yi + 1) % freq_y, xi % freq_x)]
    c11 = grid[np.ix_((yi + 1) % freq_y, (xi + 1) % freq_x)]
    top = c00 * (1.0 - u[None, :]) + c10 * u[None, :]
    bot = c01 * (1.0 - u[None, :]) + c11 * u[None, :]
    return top * (1.0 - v[:, None]) + bot * v[:, None]


def fbm(freq, octaves, seed, gain=0.55, stretch=1):
    total = np.zeros((SIZE, SIZE), dtype=np.float32)
    amp, norm = 1.0, 0.0
    for idx in range(octaves):
        scale = 2**idx
        total += value_noise(freq * scale, max(1, freq * scale // stretch), seed + idx * 31) * amp
        norm += amp
        amp *= gain
    return total / norm


def ridged(freq, octaves, seed, stretch=1):
    return 1.0 - np.abs(fbm(freq, octaves, seed, stretch=stretch) * 2.0 - 1.0)


def warp(field, strength, seed):
    dx = (fbm(4, 3, seed) - 0.5) * strength
    dy = (fbm(4, 3, seed + 7) - 0.5) * strength
    yy, xx = np.mgrid[0:SIZE, 0:SIZE].astype(np.float32)
    return ndimage.map_coordinates(field, [yy + dy, xx + dx], order=1, mode="grid-wrap")


def worley(cells, seed, jitter=0.85):
    rng = np.random.default_rng(seed)
    px = (np.arange(cells)[None, :] + 0.5 + (rng.random((cells, cells)) - 0.5) * jitter) / cells
    py = (np.arange(cells)[:, None] + 0.5 + (rng.random((cells, cells)) - 0.5) * jitter) / cells
    ids = rng.random((cells, cells)).astype(np.float32)
    gx = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)[None, :]
    gy = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)[:, None]
    d1 = np.full((SIZE, SIZE), 1e9, dtype=np.float32)
    d2 = np.full((SIZE, SIZE), 1e9, dtype=np.float32)
    cell_id = np.zeros((SIZE, SIZE), dtype=np.float32)
    for cy in range(cells):
        for cx in range(cells):
            dx = np.abs(gx - px[cy, cx])
            dy = np.abs(gy - py[cy, cx])
            dist = np.sqrt(np.minimum(dx, 1.0 - dx) ** 2 + np.minimum(dy, 1.0 - dy) ** 2) * cells
            closer = dist < d1
            d2 = np.where(closer, d1, np.minimum(d2, dist))
            cell_id = np.where(closer, ids[cy, cx], cell_id)
            d1 = np.where(closer, dist, d1)
    return d1, d2 - d1, cell_id


def dots(count, radius, seed):
    rng = np.random.default_rng(seed)
    field = np.zeros((SIZE, SIZE), dtype=np.float32)
    ys = rng.integers(0, SIZE, count)
    xs = rng.integers(0, SIZE, count)
    field[ys, xs] = rng.random(count).astype(np.float32) * 0.6 + 0.4
    field = ndimage.gaussian_filter(field, radius, mode="wrap")
    return np.clip(field / (field.max() * 0.35 + 1e-6), 0.0, 1.0)


def scratches(count, max_len, width, seed):
    rng = np.random.default_rng(seed)
    img = Image.new("L", (SIZE, SIZE), 0)
    draw = ImageDraw.Draw(img)
    for _ in range(count):
        x0, y0 = rng.random(2) * SIZE
        angle = rng.random() * np.pi
        length = (0.2 + rng.random() * 0.8) * max_len
        x1 = x0 + np.cos(angle) * length
        y1 = y0 + np.sin(angle) * length
        shade = int(120 + rng.random() * 135)
        for ox in (-SIZE, 0, SIZE):
            for oy in (-SIZE, 0, SIZE):
                draw.line([(x0 + ox, y0 + oy), (x1 + ox, y1 + oy)], fill=shade, width=width)
    return np.asarray(img, dtype=np.float32) / 255.0


def blur(field, sigma):
    return ndimage.gaussian_filter(field, sigma, mode="wrap")


def normalize(field):
    low, high = np.percentile(field, 1), np.percentile(field, 99)
    return np.clip((field - low) / (high - low + 1e-6), 0.0, 1.0)


def cavity_ao(height, sigma, strength, floor):
    cavity = blur(height, sigma) - height
    broad = blur(height, sigma * 4) - height
    ao = 1.0 - np.clip(cavity * strength + broad * strength * 0.5, 0.0, 1.0)
    return np.clip(ao, floor, 1.0)


def height_to_normal(height, strength):
    dx = ndimage.sobel(height, axis=1, mode="wrap") * strength / 8.0
    dy = ndimage.sobel(height, axis=0, mode="wrap") * strength / 8.0
    length = np.sqrt(dx * dx + dy * dy + 1.0)
    rgb = np.stack([-dx / length, dy / length, 1.0 / length], axis=-1) * 0.5 + 0.5
    return np.clip(rgb * 255.0, 0, 255).astype(np.uint8)


def tint_mask(lum, warm, mean_target=0.8):
    lum = lum - lum.mean() + mean_target
    r = lum * (1.0 + warm * 0.035)
    g = lum
    b = lum * (1.0 - warm * 0.035)
    return np.clip(np.stack([r, g, b], axis=-1), 0.28, 1.0)


def save_set(prefix, height, albedo, ao, normal_strength):
    Image.fromarray((albedo * 255.0).astype(np.uint8), mode="RGB").save(os.path.join(OUT_DIR, f"{prefix}_Albedo.png"))
    Image.fromarray(height_to_normal(height, normal_strength), mode="RGB").save(
        os.path.join(OUT_DIR, f"{prefix}_Normal.png")
    )
    Image.fromarray((ao * 255.0).astype(np.uint8), mode="L").save(os.path.join(OUT_DIR, f"{prefix}_AO.png"))
    print("  wrote", prefix)


def build_chitin():
    d1, edge, cell = worley(9, 101)
    crevice = 1.0 - np.clip(edge / 0.09, 0.0, 1.0)
    dome = np.clip(1.0 - d1 * 0.9, 0.0, 1.0) ** 0.6
    growth = ridged(48, 3, 109, stretch=4) * dome
    pits = dots(5000, 1.2, 113)
    grain = fbm(128, 3, 117)
    height = normalize(dome * 0.55 - crevice * 0.6 + growth * 0.12 - pits * 0.15 + grain * 0.08 + cell * 0.1)
    ao = cavity_ao(height, 3.0, 3.2, 0.3) * (1.0 - crevice * 0.45)
    lum = 0.55 * ao + 0.25 * cell + 0.18 * grain - pits * 0.18 + growth * 0.1
    lum = normalize(lum) * 0.62
    save_set("Chitin", height, tint_mask(lum, 0.4, 0.8), ao, 9.0)


def build_alien_flesh():
    base = warp(fbm(6, 5, 201), 60, 203)
    veins = warp(ridged(5, 4, 211), 80, 213) ** 7.0
    fine_veins = warp(ridged(14, 3, 217), 30, 219) ** 9.0
    pores = dots(9000, 1.1, 223)
    wrinkles = ridged(24, 3, 229, stretch=3) ** 3.0
    grain = fbm(160, 2, 233)
    height = normalize(base * 0.5 + veins * 0.45 + fine_veins * 0.2 - pores * 0.18 + wrinkles * 0.15 + grain * 0.05)
    ao = cavity_ao(height, 4.0, 2.6, 0.35)
    blotch = blur(dots(160, 9.0, 239), 4.0)
    lum = 0.5 * ao + 0.3 * base - veins * 0.35 - fine_veins * 0.15 - blotch * 0.2 + grain * 0.12
    lum = normalize(lum) * 0.58
    save_set("AlienFlesh", height, tint_mask(lum, 0.6, 0.8), ao, 7.0)


def build_fungus():
    d1, edge, cell = worley(14, 307)
    spots = np.clip(1.0 - d1 * 1.6, 0.0, 1.0) ** 1.5
    gills = ridged(64, 3, 313, stretch=6) ** 2.0
    spongy = dots(7000, 1.4, 317)
    grain = fbm(128, 3, 319)
    height = normalize(spots * 0.5 + gills * 0.25 - spongy * 0.3 + grain * 0.1 - (1.0 - np.clip(edge / 0.06, 0, 1)) * 0.12)
    ao = cavity_ao(height, 3.0, 3.0, 0.32)
    lum = normalize(0.5 * ao + spots * 0.35 + cell * 0.12 - spongy * 0.2 + grain * 0.12) * 0.6
    save_set("Fungus", height, tint_mask(lum, 0.2, 0.8), ao, 7.5)


def build_bark():
    ridges = warp(ridged(10, 4, 401, stretch=6), 40, 403)
    cracks = warp(ridged(7, 3, 409, stretch=5), 25, 411) ** 10.0
    plates = blur(worley(12, 419, 0.9)[2], 10.0)
    lichen = blur(dots(900, 2.5, 421), 1.5)
    grain = fbm(128, 3, 431, stretch=3)
    height = normalize(ridges * 0.55 - cracks * 0.7 + plates * 0.12 + grain * 0.12 + lichen * 0.08)
    ao = cavity_ao(height, 3.5, 3.5, 0.22)
    lum = normalize(0.55 * ao + ridges * 0.2 + plates * 0.1 + grain * 0.15 - cracks * 0.3 + lichen * 0.2) * 0.66
    save_set("Bark", height, tint_mask(lum, 0.5, 0.78), ao, 10.0)


def build_foliage():
    midribs = warp(ridged(6, 2, 503, stretch=1), 120, 505) ** 12.0
    veins = warp(ridged(18, 3, 509), 40, 511) ** 8.0
    _, cell_edge, cell = worley(40, 521, 0.95)
    cells = np.clip(cell_edge / 0.25, 0.0, 1.0)
    mottle = warp(fbm(8, 4, 541), 50, 543)
    spots = dots(700, 2.2, 547)
    height = normalize(cells * 0.12 + midribs * 0.45 + veins * 0.3 + mottle * 0.25 - spots * 0.12)
    ao = cavity_ao(height, 2.5, 2.4, 0.4)
    lum = 0.45 * ao + mottle * 0.35 + midribs * 0.3 + veins * 0.15 + cell * 0.06 - spots * 0.25
    lum = normalize(lum) * 0.56
    save_set("Foliage", height, tint_mask(lum, -0.3, 0.8), ao, 6.0)


def build_armor():
    dents = fbm(10, 4, 601)
    fine = fbm(192, 2, 603)
    scratch = scratches(260, 70, 1, 605) + scratches(40, 140, 2, 607) * 0.7
    chips = np.clip(dots(700, 1.0, 611) + dots(25, 2.5, 613) * 0.6, 0.0, 1.0)
    grime = warp(fbm(6, 4, 617), 60, 619) ** 2.2
    height = normalize(dents * 0.35 + fine * 0.08 - scratch * 0.3 - chips * 0.2)
    ao = np.clip(cavity_ao(height, 3.0, 2.2, 0.45) * (1.0 - grime * 0.35), 0.4, 1.0)
    lum = normalize(0.7 - grime * 0.5 - chips * 0.22 + scratch * 0.3 + fine * 0.12) * 0.42
    save_set("Armor", height, tint_mask(lum, 0.15, 0.84), ao, 5.0)


def build_metal():
    brushed = fbm(4, 2, 701, stretch=1) * 0.3 + value_noise(512, 8, 703) * 0.7
    scratch = scratches(420, 50, 1, 707)
    pitting = dots(6000, 0.9, 709)
    rust = np.clip(warp(fbm(6, 5, 711), 70, 713) * 1.8 - 0.95, 0.0, 1.0)
    height = normalize(brushed * 0.15 - scratch * 0.3 - pitting * 0.4 - rust * 0.3)
    ao = cavity_ao(height, 2.5, 2.5, 0.45)
    lum = normalize(0.6 + brushed * 0.15 + scratch * 0.3 - pitting * 0.3 - rust * 0.6) * 0.5
    save_set("Metal", height, tint_mask(lum, 0.25, 0.82), ao, 4.0)


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    for builder in (build_chitin, build_alien_flesh, build_fungus, build_bark, build_foliage, build_armor, build_metal):
        builder()
    print("PBR detail sets written to", OUT_DIR)


if __name__ == "__main__":
    main()

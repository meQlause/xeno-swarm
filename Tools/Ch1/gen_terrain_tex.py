"""Ch1 stage 2: tileable 512px terrain layer textures with baked relief (no normal maps). Writes into Assets/Materials/Terrain."""
import numpy as np
from scipy import ndimage as ndi
from scipy.spatial import cKDTree
from PIL import Image

OUT = "D:/game/AlienLastStand/Assets/Materials/Terrain/"
N = 512
GX, GY = np.meshgrid(np.arange(N) / N, np.arange(N) / N)
GRID = np.stack([GX.ravel(), GY.ravel()], 1)


def fbm(seed, octaves=((2, 1.0), (5, 0.55), (12, 0.3), (28, 0.18))):
    rng = np.random.default_rng(seed)
    acc = np.zeros((N, N))
    for freq, amp in octaves:
        a = ndi.gaussian_filter(rng.standard_normal((N, N)), N / freq / 2.2, mode="wrap")
        acc += amp * a / (a.std() + 1e-9)
    return acc / np.sqrt(sum(a * a for _, a in octaves))


def voronoi(count, seed, jitter=0.0):
    rng = np.random.default_rng(seed)
    pts = rng.random((count, 2))
    tree = cKDTree(pts, boxsize=1.0)
    d, idx = tree.query(GRID, k=2)
    return d[:, 0].reshape(N, N), d[:, 1].reshape(N, N), idx[:, 0].reshape(N, N)


def emboss(height, strength, light=(-0.7, -0.7)):
    gy = np.roll(height, -1, 0) - np.roll(height, 1, 0)
    gx = np.roll(height, -1, 1) - np.roll(height, 1, 1)
    return np.clip(0.5 + strength * (gx * light[0] + gy * light[1]), 0, 1)


def colour(base, tint_a, tint_b, mix, shade, contrast=1.0):
    base = np.array(base, float) / 255
    a, b = np.array(tint_a, float) / 255, np.array(tint_b, float) / 255
    c = base[None, None] + (a - base)[None, None] * np.clip(mix, 0, 1)[..., None] + (b - base)[None, None] * np.clip(-mix, 0, 1)[..., None]
    lit = (0.78 + (shade - 0.5) * 1.1 * contrast)[..., None]
    return np.clip(c * lit, 0, 1)


def save(name, img):
    Image.fromarray((np.clip(img, 0, 1) * 255).astype(np.uint8), "RGB").save(OUT + name)


def cracked_dirt():
    f1, f2, cell = voronoi(70, 11)
    cr = np.clip((f2 - f1) / 0.012, 0, 1)
    rng = np.random.default_rng(3)
    tone = rng.standard_normal(80)[cell] * 0.35
    warp = fbm(5)
    ripple = np.sin((GX * 9 + warp * 0.35) * np.pi * 2) * 0.5 + 0.5
    grain = fbm(6, ((60, 1.0), (140, 0.8)))
    pebble = np.clip((fbm(7, ((40, 1.0), (90, 0.6))) - 1.7) * 3, 0, 1)
    h = 0.55 * cr + 0.12 * ripple + 0.08 * grain + 0.25 * pebble + 0.05 * f1
    h = ndi.gaussian_filter(h, 0.8, mode="wrap")
    mix = tone * 0.7 + 0.65 * fbm(8) + 0.2 * grain
    shade = emboss(h, 4.8) * (0.55 + 0.45 * cr)
    return colour((150, 124, 98), (190, 158, 124), (112, 88, 70), mix, shade, 1.15)


def scorch():
    f1, f2, cell = voronoi(120, 21)
    cr = np.clip((f2 - f1) / 0.010, 0, 1)
    ash = np.clip(fbm(22) * 0.6 + 0.3, 0, 1)
    grain = fbm(23, ((70, 1.0), (150, 0.8)))
    chunk = np.clip((fbm(24, ((30, 1.0), (70, 0.7))) - 1.3) * 2.5, 0, 1)
    h = 0.4 * cr + 0.08 * grain + 0.3 * chunk + 0.15 * ash
    h = ndi.gaussian_filter(h, 0.7, mode="wrap")
    mix = (ash - 0.45) * 1.2 + 0.2 * grain
    shade = emboss(h, 4.5) * (0.5 + 0.5 * cr)
    return colour((52, 70, 48), (104, 126, 74), (30, 44, 38), mix, shade, 1.1)


def gravel():
    f1, f2, cell = voronoi(420, 31)
    rng = np.random.default_rng(32)
    tone = rng.standard_normal(430)[cell] * 0.5
    stone = np.clip(1 - f1 / np.maximum(f2 * 0.62, 1e-4), 0, 1) ** 0.6
    gap = np.clip((f2 - f1) / 0.006, 0, 1)
    grain = fbm(33, ((80, 1.0), (170, 0.7)))
    h = stone * 0.85 * gap + 0.03 * grain
    h = ndi.gaussian_filter(h, 0.6, mode="wrap")
    mix = tone + 0.25 * fbm(34)
    shade = emboss(h, 5.5) * (0.35 + 0.65 * gap)
    return colour((128, 112, 100), (176, 158, 140), (84, 74, 72), mix, shade, 1.2)


def violet_clay():
    f1, f2, cell = voronoi(40, 41)
    cr = np.clip((f2 - f1) / 0.016, 0, 1)
    rng = np.random.default_rng(42)
    tone = rng.standard_normal(50)[cell] * 0.3
    grain = fbm(43, ((60, 1.0), (140, 0.8)))
    dust = fbm(44)
    bone = np.clip((fbm(45, ((25, 1.0), (60, 0.8))) - 1.6) * 3, 0, 1)
    h = 0.5 * cr + 0.04 * grain + 0.2 * bone
    h = ndi.gaussian_filter(h, 0.8, mode="wrap")
    mix = tone + 0.3 * dust + 0.5 * bone
    shade = emboss(h, 7.0) * (0.55 + 0.45 * cr)
    return colour((120, 98, 120), (190, 172, 176), (78, 62, 86), mix, shade, 1.15)


save("Terrain_Sand.png", cracked_dirt())
save("Terrain_Dark.png", scorch())
save("Terrain_Rock.png", gravel())
save("Terrain_Violet.png", violet_clay())
print("ok")

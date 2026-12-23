"""Procedural textures for the elemental shot effects: one 4x4 particle sheet and two strips for trails and lightning."""
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

CELL = 256
GRID = 4
SUPER = 3


def smooth(edge0, edge1, x):
    k = np.clip((x - edge0) / (edge1 - edge0), 0, 1)
    return k * k * (3 - 2 * k)


def fbm(rng, size, octaves=5, base=3):
    out = np.zeros((size, size), np.float32)
    amp, total = 1.0, 0.0
    for octave in range(octaves):
        cells = base * 2 ** octave
        grid = rng.random((cells + 1, cells + 1)).astype(np.float32)
        layer = Image.fromarray((grid * 255).astype(np.uint8)).resize((size, size), Image.BICUBIC)
        out += np.asarray(layer, np.float32) / 255 * amp
        total += amp
        amp *= 0.55
    out /= total
    return (out - out.min()) / (out.max() - out.min())


def coords(size=CELL):
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    u = (x + 0.5) / size * 2 - 1
    v = 1 - (y + 0.5) / size * 2
    return u, v, np.hypot(u, v), np.arctan2(v, u)


def sheet_cell(light, alpha):
    _, _, r, _ = coords()
    alpha = np.clip(alpha, 0, 1) * smooth(1.0, 0.9, r)
    light = np.clip(light, 0, 1)
    return np.dstack([light, light, light, alpha])


def flame(seed):
    rng = np.random.default_rng(seed)
    u, v, _, _ = coords()
    climb = smooth(-0.8, 0.9, v)
    warp = (fbm(rng, CELL, 3, 2) - 0.5) * 1.1 * climb
    tongues = fbm(rng, CELL, 4, 5)
    tongues = np.asarray(Image.fromarray((tongues * 255).astype(np.uint8)).resize((CELL, CELL * 2), Image.BICUBIC))[:CELL] / 255
    width = 0.66 - 0.36 * climb
    side = np.abs(u + warp) / width
    lift = np.where(v < -0.3, np.abs((v + 0.3) / 0.56), np.abs((v + 0.3) / 1.2))
    body = 1 - np.sqrt(side ** 2 + lift ** 2) + (tongues - 0.62) * (0.55 + 0.75 * climb)
    alpha = smooth(0.03, 0.3, body)
    return sheet_cell(0.4 + 0.8 * smooth(0.12, 0.8, body), alpha)


def strokes(lines, glow, core=1.0):
    big = CELL * SUPER
    sharp = Image.new("L", (big, big), 0)
    draw = ImageDraw.Draw(sharp)
    for points, width, value in lines:
        scaled = [((x * 0.5 + 0.5) * big, (0.5 - y * 0.5) * big) for x, y in points]
        draw.line(scaled, fill=int(255 * value), width=max(1, int(width * big)), joint="curve")
    halo = np.asarray(sharp.filter(ImageFilter.GaussianBlur(glow * big)).resize((CELL, CELL), Image.LANCZOS), np.float32)
    line = np.asarray(sharp.resize((CELL, CELL), Image.LANCZOS), np.float32)
    return np.clip(line / 255 * core + halo / 255 * 1.6, 0, 1)


def jagged(rng, start, heading, length, steps, wander):
    points, position = [start], np.array(start, float)
    for _ in range(steps):
        angle = heading + rng.uniform(-wander, wander)
        position = position + length / steps * np.array([np.cos(angle), np.sin(angle)])
        points.append(tuple(position))
    return points


def electric(seed):
    rng = np.random.default_rng(seed)
    lines = []
    arms = rng.integers(4, 6)
    for arm in range(arms):
        heading = 2 * np.pi * (arm + rng.uniform(-0.25, 0.25)) / arms
        main = jagged(rng, (0, 0), heading, rng.uniform(0.6, 0.88), 6, 0.75)
        lines.append((main, 0.016, 1.0))
        for joint in (2, 4):
            if rng.random() < 0.75:
                fork = jagged(rng, main[joint], heading + rng.choice([-1, 1]) * 0.8, 0.28, 3, 0.6)
                lines.append((fork, 0.009, 0.8))
    _, _, r, _ = coords()
    alpha = strokes(lines, 0.016) + np.exp(-r * r * 60) * 0.9
    return sheet_cell(np.ones_like(alpha), alpha)


def snowflake():
    lines = []
    for arm in range(6):
        heading = np.pi / 3 * arm + np.pi / 6
        axis = np.array([np.cos(heading), np.sin(heading)])
        lines.append(([(0, 0), tuple(axis * 0.82)], 0.022, 1.0))
        for reach, size in ((0.36, 0.2), (0.58, 0.17)):
            for turn in (-np.pi / 3.2, np.pi / 3.2):
                tip = axis * reach + size * np.array([np.cos(heading + turn), np.sin(heading + turn)])
                lines.append(([tuple(axis * reach), tuple(tip)], 0.017, 0.95))
    alpha = strokes(lines, 0.012)
    return sheet_cell(np.ones_like(alpha), alpha)


def shard_mask(u, v, length, width, lean=0.1):
    half = width * np.clip(np.minimum((v + length) / (length * 0.75), (length - v) / (length * 1.25)), 0, 1)
    inside = np.clip((half - np.abs(u)) / 0.025, 0, 1)
    facet = np.where(u > lean * v * width, 1.0, 0.62)
    rim = np.exp(-((half - np.abs(u)) / 0.03) ** 2) * 0.35
    return inside, np.clip(facet + rim, 0, 1)


def ice_shard():
    u, v, _, _ = coords()
    inside, light = shard_mask(u, v, 0.88, 0.24)
    return sheet_cell(light, inside * 0.95)


def ice_cluster(seed):
    rng = np.random.default_rng(seed)
    u, v, _, _ = coords()
    alpha, light = np.zeros_like(u), np.zeros_like(u)
    for arm in range(9):
        angle = 2 * np.pi * arm / 9 + rng.uniform(-0.2, 0.2)
        length = rng.uniform(0.26, 0.44)
        across = -np.sin(angle) * u + np.cos(angle) * v
        along = np.cos(angle) * u + np.sin(angle) * v - length
        inside, facet = shard_mask(across, along, length, rng.uniform(0.07, 0.12))
        light = np.where(inside > alpha, facet, light)
        alpha = np.maximum(alpha, inside)
    return sheet_cell(light, alpha)


def puff(seed, softness, contrast):
    rng = np.random.default_rng(seed)
    _, _, r, _ = coords()
    cloud = fbm(rng, CELL, 5, 3)
    alpha = smooth(0.0, softness, 1 - r + (cloud - 0.55) * contrast) * (0.55 + 0.45 * cloud)
    return sheet_cell(0.7 + 0.3 * fbm(rng, CELL, 4, 4), alpha)


def prong_flash(seed):
    rng = np.random.default_rng(seed)
    _, _, r, ang = coords()
    alpha = np.exp(-r * r * 26)
    for arm in range(5):
        heading = 2 * np.pi * arm / 5 + rng.uniform(-0.25, 0.25)
        reach = rng.uniform(0.6, 0.92)
        off = np.abs((ang - heading + np.pi) % (2 * np.pi) - np.pi)
        spread = r * np.sin(np.minimum(off, np.pi / 2))
        half = 0.13 * np.clip(1 - r / reach, 0, 1) * smooth(-0.05, 0.25, r)
        alpha = np.maximum(alpha, smooth(half + 0.015, half * 0.5, spread) * (off < 1.2) * (r < reach))
    return sheet_cell(np.ones_like(alpha), alpha)


def swirl():
    _, _, r, ang = coords()
    phase = ang * 3 + np.log(np.maximum(r, 0.02)) * 5.5
    arms = np.clip(np.cos(phase), 0, 1) ** 2.2
    alpha = arms * smooth(0.98, 0.45, r) * smooth(0.06, 0.32, r) + np.exp(-((r - 0.24) / 0.05) ** 2) * 0.8
    return sheet_cell(np.ones_like(alpha), alpha)


def glow_dot():
    _, _, r, _ = coords()
    return sheet_cell(np.ones_like(r), np.exp(-r * r * 6) * 0.75 + np.exp(-r * r * 60) * 0.6)


def element_sheet():
    cells = [flame(11), flame(12), flame(13), flame(14)]
    cells += [electric(21), electric(22), electric(23), electric(24)]
    cells += [snowflake(), ice_shard(), ice_cluster(31), puff(32, 0.75, 0.9)]
    cells += [prong_flash(41), swirl(), puff(42, 0.6, 1.3), glow_dot()]
    rows = [np.concatenate(cells[row * GRID:(row + 1) * GRID], axis=1) for row in range(GRID)]
    return np.concatenate(rows, axis=0)


def beam_strip():
    y = np.abs((np.arange(32) + 0.5) / 32 * 2 - 1)
    profile = np.exp(-(y / 0.2) ** 2) + np.exp(-(y / 0.55) ** 2) * 0.35 * (1 - y)
    alpha = np.repeat(np.clip(profile, 0, 1)[:, None], 128, axis=1)
    return np.dstack([np.ones_like(alpha)] * 3 + [alpha])


def arc_strip():
    rng = np.random.default_rng(51)
    wide, tall = 512 * 2, 96 * 2
    sharp = Image.new("L", (wide, tall), 0)
    draw = ImageDraw.Draw(sharp)
    for sway, width, value in ((0.30, 8, 255), (0.62, 5, 200), (0.72, 4, 150)):
        count = 26
        offsets = rng.uniform(-1, 1, count + 1) * sway
        points = [(wide * step / count, tall * (0.5 + 0.5 * offsets[step])) for step in range(count + 1)]
        draw.line(points, fill=value, width=width, joint="curve")
    halo = np.asarray(sharp.filter(ImageFilter.GaussianBlur(7)).resize((512, 96), Image.LANCZOS), np.float32) / 255
    line = np.asarray(sharp.resize((512, 96), Image.LANCZOS), np.float32) / 255
    fade = smooth(1.0, 0.8, np.abs((np.arange(96) + 0.5) / 96 * 2 - 1))[:, None]
    alpha = np.clip(line + halo * 1.5, 0, 1) * fade
    return np.dstack([np.ones_like(alpha)] * 3 + [alpha])


def save(array, path):
    Image.fromarray((np.clip(array, 0, 1) * 255).astype(np.uint8), "RGBA").save(path)


def build(folder):
    save(element_sheet(), folder / "VFX_ShotElements.png")
    save(beam_strip(), folder / "VFX_ShotBeam.png")
    save(arc_strip(), folder / "VFX_ShotArc.png")

"""Procedural textures for enemy attacks: one 4x4 particle sheet and one danger marking per boss and shape."""
import pathlib
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1] / "ShotVfx"))
from textures import CELL, coords, fbm, jagged, sheet_cell, smooth, strokes  # noqa: E402

GRID = 4
RED, HOT = np.array([1.0, 0.13, 0.05]), np.array([1.0, 0.55, 0.22])


def noise(seed, octaves=5, base=3, size=CELL):
    return fbm(np.random.default_rng(seed), size, octaves, base)


def splat(seed, arms, reach):
    rng = np.random.default_rng(seed)
    u, v, r, ang = coords()
    edge = np.full_like(r, 0.4)
    alpha = np.zeros_like(r)
    for arm in range(arms):
        heading = 2 * np.pi * (arm + rng.uniform(-0.35, 0.35)) / arms
        length, width = rng.uniform(0.5, 1) * reach, rng.uniform(0.05, 0.1)
        off = np.abs((ang - heading + np.pi) % (2 * np.pi) - np.pi)
        edge += np.exp(-(off / 0.22) ** 2) * length * 0.35
        x, y = np.cos(heading) * (0.45 + length * 0.4), np.sin(heading) * (0.45 + length * 0.4)
        alpha = np.maximum(alpha, smooth(width + 0.02, width - 0.02, np.hypot(u - x, v - y)))
    edge += (noise(seed + 1, 4, 4) - 0.5) * 0.18
    body = smooth(edge + 0.02, edge - 0.03, r)
    alpha = np.maximum(alpha, body)
    rim = np.exp(-((edge - r) / 0.05) ** 2)
    glint = smooth(0.13, 0.05, np.hypot(u + 0.14, v - 0.16))
    return sheet_cell(0.55 + 0.4 * rim + 0.5 * glint + 0.12 * noise(seed + 2), alpha)


def droplet():
    u, v, _, _ = coords()
    half = 0.36 * np.sqrt(np.clip(1 - ((v + 0.28) / 0.52) ** 2, 0, 1)) * (v < -0.1)
    half = np.maximum(half, 0.34 * np.clip((0.85 - v) / 0.95, 0, 1) ** 1.6 * (v >= -0.1))
    alpha = smooth(0.0, 0.03, half - np.abs(u))
    shine = smooth(0.14, 0.04, np.hypot(u + 0.13, v + 0.18))
    return sheet_cell(0.6 + 0.6 * shine + 0.25 * smooth(0.1, 0, half - np.abs(u)), alpha)


def spore_cloud(seed):
    rng = np.random.default_rng(seed)
    _, _, r, _ = coords()
    cloud = noise(seed, 5, 3)
    base = smooth(0.0, 0.8, np.clip(1 - r, 0, 1) * (0.5 + 1.4 * cloud) - 0.05) * (0.4 + 0.5 * cloud)
    dots = Image.new("L", (CELL * 2, CELL * 2), 0)
    draw = ImageDraw.Draw(dots)
    for _ in range(170):
        angle, reach, size = rng.uniform(0, 2 * np.pi), np.sqrt(rng.random()) * 0.82, rng.uniform(1.5, 5)
        x, y = CELL + np.cos(angle) * reach * CELL, CELL + np.sin(angle) * reach * CELL
        draw.ellipse((x - size, y - size, x + size, y + size), fill=int(rng.uniform(120, 255)))
    specks = np.asarray(dots.resize((CELL, CELL), Image.LANCZOS), np.float32) / 255
    return sheet_cell(0.62 + 0.25 * cloud + specks * 0.6, base + specks * smooth(0.95, 0.5, r))


def spore_mote():
    u, v, r, ang = coords()
    fuzz = 0.42 + 0.035 * np.cos(ang * 17)
    alpha = smooth(fuzz + 0.05, fuzz - 0.05, r) + np.exp(-r * r * 7) * 0.4
    return sheet_cell(0.55 + 0.6 * smooth(0.5, 0, np.hypot(u + 0.12, v - 0.14)), alpha)


def dust(seed):
    _, _, r, _ = coords()
    cloud, fine = noise(seed, 6, 3), noise(seed + 1, 5, 8)
    body = np.clip(1 - r, 0, 1)
    alpha = smooth(0.0, 0.75, body * (0.55 + 1.5 * cloud) - 0.06) * (0.55 + 0.45 * fine)
    _, v, _, _ = coords()
    return sheet_cell(0.62 + 0.3 * cloud + 0.16 * v, alpha)


def claw_arc():
    u, v, _, _ = coords()
    outer, inner = np.hypot(u, v + 0.35), np.hypot(u, v + 0.62)
    body = np.minimum(1.12 - outer, inner - 1.12 + 0.05)
    streak = 0.75 + 0.25 * np.sin((outer - inner) * 90)
    alpha = smooth(0, 0.1, body) * smooth(0.98, 0.5, np.abs(u)) * streak
    return sheet_cell(0.6 + 0.6 * smooth(0.02, 0.22, body), alpha)


def scratches():
    u, v, _, _ = coords()
    alpha = np.zeros_like(u)
    for index, shift in enumerate((-0.42, 0.0, 0.42)):
        bend = shift + 0.16 * (v ** 2) - 0.1
        length = 0.9 - 0.16 * abs(index - 1)
        half = 0.085 * np.clip(1 - (v / length) ** 2, 0, 1) ** 0.8
        alpha = np.maximum(alpha, smooth(half + 0.012, half - 0.02, np.abs(u - bend)) * (np.abs(v) < length))
    return sheet_cell(np.ones_like(u), alpha)


def ink(seed):
    """Wet ink: a soft uneven pool with hair-thin runs."""
    strands = np.random.default_rng(seed)
    _, _, r, _ = coords()
    cloud, fine = noise(seed, 5, 2), noise(seed + 1, 5, 6)
    pool = smooth(0.12, 0.5, np.clip(1 - r, 0, 1) * (0.35 + 1.3 * cloud)) * (0.5 + 0.45 * fine)
    lines = [(jagged(strands, (0, 0), strands.uniform(0, 6.28), strands.uniform(0.6, 0.92), 9, 0.7), 0.011, 0.9)
             for _ in range(16)]
    return sheet_cell(0.5 + 0.7 * cloud, np.maximum(pool, strokes(lines, 0.005) * 0.85))


def cracks(seed):
    rng = np.random.default_rng(seed)
    lines = []
    for arm in range(9):
        heading = 2 * np.pi * (arm + rng.uniform(-0.3, 0.3)) / 9
        main = jagged(rng, (0, 0), heading, rng.uniform(0.6, 0.95), 7, 0.5)
        for step in range(len(main) - 1):
            lines.append((main[step:step + 2], 0.034 * (1 - step / 7.5), 1.0))
        for joint in (2, 4):
            fork = jagged(rng, main[joint], heading + rng.choice([-1, 1]) * 0.9, 0.32, 3, 0.5)
            lines.append((fork, 0.011, 0.9))
    _, _, r, _ = coords()
    alpha = np.clip(strokes(lines, 0.006) + smooth(0.24, 0.05, r) * 0.8, 0, 1)
    return sheet_cell(np.ones_like(alpha), alpha)


def ghost_hand():
    lines = [([(-0.05, -0.85), (0, -0.2)], 0.2, 0.8)]
    for tip, bend in (((-0.62, 0.42), (-0.42, 0.12)), ((-0.3, 0.84), (-0.24, 0.42)), ((0.04, 0.92), (0.02, 0.46)),
                      ((0.36, 0.8), (0.26, 0.38)), ((0.66, 0.22), (0.42, -0.02))):
        lines.append(([(0, -0.15), bend, tip], 0.052, 1.0))
    alpha = strokes(lines, 0.03)
    _, v, _, _ = coords()
    return sheet_cell(0.8 + 0.2 * v, alpha * smooth(-0.95, -0.1, v))


def memory_shard(seed):
    rng = np.random.default_rng(seed)
    u, v, _, _ = coords()
    alpha = np.full_like(u, 10.0)
    for angle, limit in ((0.2, 0.5), (1.5, 0.72), (2.5, 0.55), (3.5, 0.6), (4.8, 0.7), (5.6, 0.62)):
        alpha = np.minimum(alpha, limit - (u * np.cos(angle) + v * np.sin(angle)))
    face = smooth(0, 0.02, alpha)
    rim = smooth(0.07, 0.0, alpha)
    lines = 0.5 + 0.5 * np.sin((v + noise(seed, 3, 3) * 0.3) * 38)
    return sheet_cell(0.45 + 0.25 * lines * rng.uniform(0.8, 1) + 0.6 * rim, face * (0.55 + 0.45 * rim))


def soft_glow():
    _, _, r, _ = coords()
    return sheet_cell(np.ones_like(r), np.exp(-r * r * 5) * 0.8 + np.exp(-r * r * 40) * 0.5)


def strike_sheet():
    cells = [splat(101, 9, 1.0), splat(102, 12, 1.2), droplet(), spore_mote()]
    cells += [spore_cloud(111), spore_cloud(112), dust(121), dust(122)]
    cells += [claw_arc(), scratches(), ink(131), cracks(141)]
    cells += [ghost_hand(), memory_shard(151), cracks(142), soft_glow()]
    rows = [np.concatenate(cells[row * GRID:(row + 1) * GRID], axis=1) for row in range(GRID)]
    return np.concatenate(rows, axis=0)


def grid(wide, tall):
    y, x = np.mgrid[0:tall, 0:wide].astype(np.float32)
    return (x + 0.5) / wide, 1 - (y + 0.5) / tall


def stretched(seed, wide, tall, octaves=4, base=3):
    field = Image.fromarray((noise(seed, octaves, base) * 255).astype(np.uint8))
    return np.asarray(field.resize((wide, tall), Image.BICUBIC), np.float32) / 255


def painted(edge, pattern, accent, wash=0.2):
    """Red rim that stays the same for every boss, with the boss's own pattern and accent colour inside."""
    edge, pattern = np.clip(edge, 0, 1), np.clip(pattern, 0, 1)
    alpha = np.clip(wash + edge * 0.75 + pattern * 0.6, 0, 0.95)
    color = RED + (HOT - RED) * edge[..., None] * 0.6
    color = color + (np.array(accent) - color) * pattern[..., None] * 0.75
    return np.dstack([color, alpha])


def strand_lines(wide, tall, seed, count, sway, width):
    rng = np.random.default_rng(seed)
    image = Image.new("L", (wide * 2, tall * 2), 0)
    draw = ImageDraw.Draw(image)
    for _ in range(count):
        middle, phase, turns = rng.uniform(0.15, 0.85), rng.uniform(0, 6.28), rng.integers(1, 4)
        along = np.linspace(0, 1, 60)
        across = middle + sway * np.sin(along * turns * 2 * np.pi + phase) * rng.uniform(0.5, 1)
        points = [(float(x) * wide * 2, float(1 - y) * tall * 2) for x, y in zip(across, along)]
        draw.line(points, fill=int(rng.uniform(130, 255)), width=int(rng.uniform(*width)), joint="curve")
    return np.asarray(image.resize((wide, tall), Image.LANCZOS), np.float32) / 255


def chevrons(along, across, count):
    phase = (along * count - np.abs(across - 0.5) * 1.5) % 1
    return smooth(0.62, 0.7, phase) * smooth(0.98, 0.9, phase)


def lane_marking(kind, accent, seed):
    wide, tall = 128, 640
    across, along = grid(wide, tall)
    border = np.minimum(np.minimum(across, 1 - across), np.minimum(along, 1 - along) * tall / wide)
    edge = smooth(0.1, 0.02, border)
    rough = stretched(seed, wide, tall)
    pattern = {
        "roots": lambda: strand_lines(wide, tall, seed, 9, 0.16, (6, 16)),
        "hair": lambda: strand_lines(wide, tall, seed, 26, 0.1, (2, 5)),
        "veins": lambda: strand_lines(wide, tall, seed, 6, 0.2, (10, 26)),
        "spines": lambda: chevrons(along, across, 11) * 0.9,
        "ripples": lambda: smooth(0.55, 0.85, np.sin((along * 26 + rough * 2.4) * 2 * np.pi) * 0.5 + 0.5) * 0.7,
        "claws": lambda: np.maximum(chevrons(along, across, 5), smooth(0.03, 0.01, np.abs(across % 0.25 - 0.125)) * 0.5),
    }[kind]()
    return painted(edge, pattern, accent)


def spore_spots(seed, size):
    rng = np.random.default_rng(seed)
    image = Image.new("L", (size * 2, size * 2), 0)
    draw = ImageDraw.Draw(image)
    for spot in range(60):
        angle, reach, width = spot * 2.4, np.sqrt((spot + 0.5) / 60) * 0.8 * size, rng.uniform(5, 26)
        x, y = size + np.cos(angle) * reach, size + np.sin(angle) * reach
        draw.ellipse((x - width, y - width, x + width, y + width), fill=int(rng.uniform(110, 230)))
        draw.ellipse((x - width / 2, y - width / 2, x + width / 2, y + width / 2), fill=60)
    return np.asarray(image.resize((size, size), Image.LANCZOS), np.float32) / 255


def disc_marking(kind, accent, seed):
    size = 384
    across, along = grid(size, size)
    u, v = across * 2 - 1, along * 2 - 1
    r, ang = np.hypot(u, v), np.arctan2(v, u)
    edge = smooth(0.86, 0.95, r) * smooth(1.0, 0.975, r)
    rough = stretched(seed, size, size, 5, 3)
    pattern = {
        "cracks": lambda: np.asarray(Image.fromarray((cracks(seed)[..., 3] * 255).astype(np.uint8)).resize((size, size)),
                                     np.float32) / 255,
        "spores": lambda: spore_spots(seed, size),
        "shards": lambda: smooth(0.1, 0.02, np.abs((ang * 9 / np.pi + rough * 0.8) % 1 - 0.5) * r) * smooth(0.1, 0.4, r),
        "eyes": lambda: np.exp(-((r - 0.55) / 0.035) ** 2) + np.exp(-((r - 0.26) / 0.05) ** 2)
        + smooth(0.86, 0.95, np.cos(ang * 12)) * smooth(0.55, 0.6, r) * smooth(0.82, 0.78, r),
        "target": lambda: np.exp(-((r - 0.62) / 0.03) ** 2) + smooth(0.93, 0.97, np.abs(np.cos(ang * 2))) * (r > 0.45),
    }[kind]()
    image = painted(edge, pattern * smooth(0.97, 0.85, r), accent)
    image[..., 3] *= smooth(1.0, 0.985, r)
    return image


def cone_marking(kind, accent, seed):
    size = 256
    across, along = grid(size, size)
    edge = np.maximum(smooth(0.93, 0.975, along), smooth(0.045, 0.012, np.minimum(across, 1 - across)))
    if kind == "claws":
        pattern = smooth(0.1, 0.03, np.abs((across * 4 + (along - 0.5) ** 2 * 1.2) % 1 - 0.5)) * smooth(0.1, 0.5, along)
        pattern = pattern + np.exp(-(((along * 3) % 1 - 0.5) / 0.07) ** 2) * 0.35
    else:
        pattern = strand_lines(size, size, seed, 22, 0.05, (3, 7)) * smooth(0.0, 0.4, along)
    return painted(edge, pattern, accent)


def ring_marking(kind, accent, seed):
    wide, tall = 128, 256
    across, along = grid(wide, tall)
    front = smooth(0.7, 0.95, across) * smooth(1.0, 0.97, across)
    waves = {"spores": 5, "sand": 9, "whisper": 3, "beat": 2}[kind]
    swing = np.sin((along * waves) * 2 * np.pi) * 0.09
    pattern = np.exp(-((across - 0.55 - swing) / 0.1) ** 2) + np.exp(-((across - 0.28 + swing) / 0.07) ** 2) * 0.6
    if kind in ("spores", "sand"):
        pattern = pattern * (0.5 + 0.8 * stretched(seed, wide, tall, 4, 4))
    image = painted(front, pattern, accent, 0.12)
    image[..., 3] *= smooth(0.0, 0.3, across)
    return image


def fill_disc():
    size = 256
    across, along = grid(size, size)
    r = np.hypot(across * 2 - 1, along * 2 - 1)
    alpha = (0.14 + 0.5 * smooth(0.72, 0.98, r)) * smooth(1.0, 0.985, r)
    return np.dstack([np.ones_like(r) * channel for channel in HOT] + [alpha])


def fill_strip():
    across, along = grid(64, 256)
    alpha = (0.14 + 0.5 * smooth(0.86, 0.995, along)) * smooth(0, 0.06, np.minimum(across, 1 - across))
    return np.dstack([np.ones_like(along) * channel for channel in HOT] + [alpha])


def exposed_disc():
    size = 384
    across, along = grid(size, size)
    u, v = across * 2 - 1, along * 2 - 1
    r, ang = np.hypot(u, v), np.arctan2(v, u)
    ticks = smooth(0.6, 0.8, np.cos(ang * 4)) * smooth(0.58, 0.62, r) * smooth(0.8, 0.76, r)
    alpha = np.exp(-((r - 0.9) / 0.035) ** 2) + ticks * 0.9 + 0.12 * smooth(1, 0.2, r)
    return np.dstack([np.full_like(r, 0.35), np.ones_like(r), np.full_like(r, 0.45), np.clip(alpha, 0, 1) * (r < 1)])


AMBER, LIME, BONE = (1, 0.78, 0.25), (0.72, 1, 0.2), (1, 0.93, 0.8)
SAND, GLASS, ROSE = (1, 0.72, 0.4), (0.75, 1, 0.9), (1, 0.3, 0.42)

MARKINGS = {
    "Danger_Titan_Disc": lambda: disc_marking("cracks", LIME, 301),
    "Danger_Myco_Lane": lambda: lane_marking("roots", AMBER, 311),
    "Danger_Myco_Disc": lambda: disc_marking("spores", AMBER, 312),
    "Danger_Myco_Ring": lambda: ring_marking("spores", AMBER, 313),
    "Danger_Dune_Lane": lambda: lane_marking("ripples", SAND, 321),
    "Danger_Dune_Disc": lambda: disc_marking("cracks", SAND, 322),
    "Danger_Glass_Disc": lambda: disc_marking("shards", GLASS, 323),
    "Danger_Dune_Ring": lambda: ring_marking("sand", SAND, 324),
    "Danger_Warden_Cone": lambda: cone_marking("claws", BONE, 331),
    "Danger_Warden_Lane": lambda: lane_marking("spines", BONE, 332),
    "Danger_Warden_Dash": lambda: lane_marking("claws", LIME, 333),
    "Danger_Warden_Disc": lambda: disc_marking("cracks", BONE, 334),
    "Danger_Memory_Lane": lambda: lane_marking("hair", BONE, 341),
    "Danger_Memory_Cone": lambda: cone_marking("hair", BONE, 342),
    "Danger_Memory_Disc": lambda: disc_marking("eyes", BONE, 343),
    "Danger_Memory_Ring": lambda: ring_marking("whisper", BONE, 344),
    "Danger_Heart_Lane": lambda: lane_marking("veins", ROSE, 351),
    "Danger_Heart_Ring": lambda: ring_marking("beat", ROSE, 352),
    "Danger_Fill_Disc": fill_disc,
    "Danger_Fill_Strip": fill_strip,
    "Danger_Exposed": exposed_disc,
}


def save(array, path):
    Image.fromarray((np.clip(array, 0, 1) * 255).astype(np.uint8), "RGBA").save(path, optimize=True)


def build(folder):
    save(strike_sheet(), folder / "VFX_StrikeSheet.png")
    for name, make in MARKINGS.items():
        save(make(), folder / f"VFX_{name}.png")

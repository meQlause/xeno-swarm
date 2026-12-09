"""Ch1 stage 3 vegetation pass. Executed by gen_ch1_dress.py with its globals (put, rng, sample, dress, PROTECT ...).
Sway pieces (trees, grass, ferns, vines) are merged into chunk meshes by unity/load_dress.cs.txt; solid pieces (logs, stumps,
roots, branch piles) are placed as prefab instances. Needs out/forest_info.tsv (written by the ForestKit prefab builder).
To use new asset-pack pieces extend the lists below and TRIS (triangle counts, used only for the printed budget)."""
import math
import os
import numpy as np
from scipy import ndimage as ndi

TALL = {"Umbrella_Tree_A": 1.2, "Umbrella_Tree_B": 1.2, "Spiral_Tree_A": 0.9, "Spiral_Tree_B": 0.9, "Stalk_Tree_A": 1.0,
        "Stalk_Tree_B": 1.0, "Willow_Tree_A": 1.1, "Willow_Tree_B": 1.1, "Dead_Tree_A": 0.5, "Dead_Tree_B": 0.5}
MID = ["Mid_Bulb_Tree_A", "Mid_Bulb_Tree_B", "Mid_Fan_Tree_A", "Mid_Fan_Tree_B"]
CARPETS = ["Alien_Grass_Carpet_A", "Alien_Grass_Carpet_B"]
CRATER_PATCH = ["Alien_Grass_Patch_Large"]
TUFTS = ["Alien_Grass_Tuft_A", "Alien_Grass_Tuft_B", "Alien_Grass_Tuft_C", "Alien_Grass_A", "Alien_Grass_B", "Alien_Grass_C"]
TALL_GRASS = ["Alien_Grass_Tall_A", "Alien_Grass_Tall_B", "Alien_Grass_Tall_C"]
FERNS = ["Alien_Fern_A", "Alien_Fern_B", "Alien_Fern_C"]
BUSHES = ["Alien_Bush_A", "Alien_Bush_B", "Dead_Shrub_A", "Dead_Shrub_B"]
FLOWERS = ["Alien_Flower_Glow", "Glow_Mushrooms_A", "Glow_Mushrooms_B"]
VINES = ["Creeping_Vines_A", "Creeping_Vines_B"]
LOGS, STUMPS, BRANCHES, ROOTS = ["Fallen_Log_A", "Fallen_Log_B"], ["Stump_A", "Stump_B"], ["Branch_Pile_A", "Branch_Pile_B"], ["Root_Tangle"]
TRIS = {"Umbrella_Tree_A": 445, "Umbrella_Tree_B": 657, "Spiral_Tree_A": 520, "Spiral_Tree_B": 514, "Stalk_Tree_A": 618,
        "Stalk_Tree_B": 598, "Willow_Tree_A": 666, "Willow_Tree_B": 658, "Dead_Tree_A": 269, "Dead_Tree_B": 522,
        "Mid_Bulb_Tree_A": 242, "Mid_Bulb_Tree_B": 270, "Mid_Fan_Tree_A": 220, "Mid_Fan_Tree_B": 190, "Alien_Grass_Carpet_A": 250,
        "Alien_Grass_Carpet_B": 250, "Alien_Grass_Patch_Large": 144, "Alien_Grass_Tuft_A": 36, "Alien_Grass_Tuft_B": 36,
        "Alien_Grass_Tuft_C": 36, "Alien_Grass_A": 52, "Alien_Grass_B": 48, "Alien_Grass_C": 52, "Alien_Grass_Tall_A": 84,
        "Alien_Grass_Tall_B": 84, "Alien_Grass_Tall_C": 84, "Alien_Fern_A": 80, "Alien_Fern_B": 88, "Alien_Fern_C": 80,
        "Alien_Bush_A": 168, "Alien_Bush_B": 64, "Dead_Shrub_A": 128, "Dead_Shrub_B": 128, "Alien_Flower_Glow": 56,
        "Glow_Mushrooms_A": 90, "Glow_Mushrooms_B": 90, "Creeping_Vines_A": 73, "Creeping_Vines_B": 73}
GM = 6.5
SPACING = 1.3
NEAR_PATH = 60.0
BASE_SPACING = 0.95
BASE_FILL = 0.92
CARPET_SHARE = 0.04
TALL_SPACING = 2.0
TALL_GM = 1.6
AREA_IDS = ["A1", "A2", "A3", "A4", "A5", "A6", "A7"]
GRASS_MULT = {"A1": 0.3, "A2": 0.8, "A3": 0.45, "A4": 1.0, "A5": 0.6, "A6": 0.55, "A7": 0.4}
TREE_MULT = {"A1": 0.12, "A2": 0.3, "A3": 0.18, "A4": 1.6, "A5": 0.55, "A6": 0.35, "A7": 0.3}
TALL_CAP, MID_CAP = 520, 230
X0, Z0, N = NS["X0"], NS["Z0"], NS["N"]
SXM, SZM = NS["SX"], NS["SZ"]
CENTRES = np.array([AREAS[a]["centre"] for a in AREA_IDS], float)
INFO = {}
for row in open(os.path.join(HERE, "out", "forest_info.tsv")):
    cells = row.split()
    INFO[cells[0]] = {"w": float(cells[2]), "h": float(cells[3]), "d": float(cells[4]), "rad": float(cells[5])}
for name, spec in INFO.items():
    if name in TALL or name in MID:
        trunk = min(spec["rad"], 0.9) * 0.8
        add_box[name] = (trunk, trunk)
        BLOCKING.add(name)


def field(sigma_m, seed):
    gen = np.random.default_rng(seed)
    arr = ndi.gaussian_filter(gen.standard_normal((N, N)), sigma_m / 1.4, mode="wrap")
    return arr / arr.std()


CLUMP, GROVE, DETAIL, TALLF = field(11, 11), field(26, 12), field(4, 13), field(14, 21)
PATH_LINE = np.array(L["mainPath"]["polyline"], float)


def smooth01(v):
    v = np.clip(v, 0, 1)
    return v * v * (3 - 2 * v)


def samp(arr, xs, zs):
    return ndi.map_coordinates(arr, [(zs - Z0) / SZM * (N - 1), (xs - X0) / SXM * (N - 1)], order=1)


def dist_polys(lines, xs, zs):
    best = np.full(xs.shape, 1e9)
    for line in lines:
        for i in range(len(line) - 1):
            a, d = line[i], line[i + 1] - line[i]
            t = np.clip(((xs - a[0]) * d[0] + (zs - a[1]) * d[1]) / (d @ d), 0, 1)
            best = np.minimum(best, np.hypot(xs - a[0] - t * d[0], zs - a[1] - t * d[1]))
    return best


def dist_points(points, xs, zs):
    best = np.full(xs.shape, 1e9)
    for p in points:
        best = np.minimum(best, np.hypot(xs - p[0], zs - p[1]))
    return best


def area_of(xs, zs):
    d = np.hypot(xs[:, None] - CENTRES[:, 0], zs[:, None] - CENTRES[:, 1])
    return d.argmin(1), d.min(1)


def candidates(spacing):
    gx = np.arange(-460, 600, spacing)
    gz = np.arange(-900, 100, spacing)
    xs, zs = np.meshgrid(gx, gz)
    xs = xs.ravel() + rng.uniform(-0.5, 0.5, xs.size) * spacing
    zs = zs.ravel() + rng.uniform(-0.5, 0.5, zs.size) * spacing
    keep = (samp(D_IN, xs, zs) > 1.0) & (samp(SLOPE, xs, zs) < 30)
    return xs[keep], zs[keep]


def context(xs, zs):
    area, centre_d = area_of(xs, zs)
    return dist_polys([PATH_LINE] + BRANCH, xs, zs), dist_points(PROTECT, xs, zs), area, centre_d


def pick(names, weights=None):
    return names[int(rng.choice(len(names), p=None if weights is None else np.array(weights) / sum(weights)))]


def axis_scale(s):
    return [s * rng.uniform(0.9, 1.12), s * rng.uniform(0.95, 1.2), s * rng.uniform(0.9, 1.12)]


HARD = np.fromfile(os.path.join(HERE, "out", "splat_base.raw"), "<f4").reshape(512, 512, 4)[..., 2]
DHDZ, DHDX = np.gradient(NS["H"], SZM / (N - 1), SXM / (N - 1))
BASE_ROWS = []


def samp_hard(xs, zs):
    return ndi.map_coordinates(HARD, [(zs - Z0) / SZM * 511, (xs - X0) / SXM * 511], order=1)


def base_grass():
    xs, zs = candidates(BASE_SPACING)
    dpath, fight, area, centre_d = context(xs, zs)
    grassy = (samp_hard(xs, zs) < 0.45) & (dpath > 1.5) & (np.hypot(xs, zs) > 14)
    density = 0.78 + 0.22 * smooth01((samp(DETAIL, xs, zs) + 1.2) / 2.4)
    chosen = grassy & (rng.random(xs.size) < BASE_FILL * density)
    xs, zs, dpath = xs[chosen], zs[chosen], dpath[chosen]
    lane = np.clip((dpath - 1.5) / 5.0, 0.0, 1.0)
    base = rng.uniform(1.4, 2.4, xs.size) * (0.7 + 0.3 * lane)
    pieces = rng.random(xs.size) < CARPET_SHARE
    yaw = rng.uniform(0, 360, xs.size)
    kinds = rng.integers(0, len(TUFTS), xs.size)
    carpet_kind = rng.integers(0, len(CARPETS), xs.size)
    for k in range(xs.size):
        if pieces[k]:
            s = base[k] * rng.uniform(0.25, 0.35)
            name = CARPETS[carpet_kind[k]]
        else:
            s = base[k]
            name = TUFTS[kinds[k]]
        BASE_ROWS.append({"prefab": name, "group": "Dress_Inst", "x": float(xs[k]), "z": float(zs[k]), "y": 0.0, "rx": 0.0,
                          "ry": float(yaw[k]), "rz": 0.0, "scale": [s * rng.uniform(0.9, 1.12), s * rng.uniform(0.95, 1.2),
                                                                    s * rng.uniform(0.9, 1.12)], "extra": "-"})


def ground_cover():
    base_grass()
    xs, zs = candidates(SPACING)
    dpath, fight, area, centre_d = context(xs, zs)
    patchy = (0.1 + 0.9 * smooth01((samp(CLUMP, xs, zs) + 0.4) / 1.4)) * (0.5 + 0.5 * smooth01((samp(DETAIL, xs, zs) + 1.2) / 2.4))
    near = 0.3 + 0.7 * np.exp(-(dpath / NEAR_PATH) ** 2)
    prob = patchy * near * np.where(np.hypot(xs, zs) < 26, 0.0, 1.0) * np.array([GRASS_MULT[a] for a in AREA_IDS])[area] * GM
    chosen = rng.random(xs.size) < np.minimum(prob, 1.0)
    for x, z, dp, fi in zip(xs[chosen], zs[chosen], dpath[chosen], fight[chosen]):
        roll = rng.random()
        if roll < 0.55 and dp > 2.5:
            put(pick(FERNS), x + rng.normal(0, 0.6), z + rng.normal(0, 0.6), "Dress_Inst", axis_scale(rng.uniform(0.9, 1.6)),
                dy=-0.05, tilt=6)
        elif roll < 0.62 and fi > 12 and dp > 5:
            put(pick(BUSHES), x, z, "Dress_Inst", axis_scale(rng.uniform(1.0, 2.0)), dy=rng.uniform(-0.1, 0.0), tilt=6)
        elif roll < 0.85 and dp > 3:
            put(pick(FLOWERS, [4, 1, 1]), x + rng.normal(0, 0.6), z + rng.normal(0, 0.6), "Dress_Inst", axis_scale(rng.uniform(1.0, 1.8)),
                dy=-0.05, tilt=8)
        elif dp > 3:
            put(pick(VINES), x, z, "Dress_Inst", axis_scale(rng.uniform(1.0, 1.8)), dy=-0.02, tilt=5)


def tall_patches():
    xs, zs = candidates(TALL_SPACING)
    dpath, fight, area, centre_d = context(xs, zs)
    din = samp(D_IN, xs, zs)
    edge = 0.25 + 0.75 * np.exp(-np.maximum(din - 2.0, 0) / 18.0)
    patch = smooth01((samp(TALLF, xs, zs) + 0.1) / 0.9)
    open_fight = 0.25 + 0.75 * smooth01((fight - 14) / 30.0)
    prob = patch * edge * open_fight * TALL_GM * (dpath > 3.5) * (fight > 11) * np.where(np.hypot(xs, zs) < 28, 0.0, 1.0)
    prob *= np.array([GRASS_MULT[a] for a in AREA_IDS])[area] ** 0.5
    chosen = rng.random(xs.size) < np.minimum(prob, 1.0)
    for x, z in zip(xs[chosen], zs[chosen]):
        for _ in range(int(rng.integers(1, 4))):
            put(pick(TALL_GRASS), x + rng.normal(0, 0.9), z + rng.normal(0, 0.9), "Dress_Inst", axis_scale(rng.uniform(0.8, 1.4)),
                dy=rng.uniform(-0.06, 0.0), tilt=7)


def crowded(placed, x, z, size, spacing=1.0):
    cx, cz = int(x // 8), int(z // 8)
    for a in (-1, 0, 1):
        for b in (-1, 0, 1):
            for ox, oz, osz in placed.get((cx + a, cz + b), []):
                if math.hypot(x - ox, z - oz) < 0.3 * (size + osz) * spacing + 1.2:
                    return True
    return False


def forest():
    xs, zs = candidates(3.0)
    dpath, fight, area, centre_d = context(xs, zs)
    din = samp(D_IN, xs, zs)
    belt = np.exp(-np.maximum(din - 2.0, 0) / 24.0)
    grove = smooth01((samp(GROVE, xs, zs) - 0.1) / 0.9)
    core = ((area == 3) | ((area == 4) & ((zs < -705) | (xs > 125)))).astype(float)
    prob = np.array([TREE_MULT[a] for a in AREA_IDS])[area] * (0.55 * belt + 0.5 * grove * (0.25 + 0.75 * core))
    corridor = 0.35 + 1.0 * np.exp(-(dpath / 30.0) ** 2)
    prob = np.where(core > 0, 0.5 * (0.45 + 0.55 * grove), prob * 0.5) * corridor * (dpath > 8) * (fight > 18)
    placed, counts = {}, {"tall": 0, "mid": 0}
    tall_names = list(TALL)
    order = rng.permutation(xs.size)
    for i in order[np.argsort(-core[order], kind="stable")]:
        if rng.random() > prob[i] or counts["tall"] >= TALL_CAP and counts["mid"] >= MID_CAP:
            continue
        x, z = float(xs[i]), float(zs[i])
        as_mid = rng.random() < 0.3 or counts["tall"] >= TALL_CAP
        name = pick(MID) if as_mid else pick(tall_names, [TALL[n] for n in tall_names])
        s = rng.uniform(0.9, 1.3) if as_mid else rng.uniform(0.7, 1.25)
        if (as_mid and counts["mid"] >= MID_CAP) or crowded(placed, x, z, INFO[name]["w"] * s) or blocked(x, z, 1.0):
            continue
        put(name, x, z, "Dress_Trees", axis_scale(s), dy=-rng.uniform(0.0, 0.4), tilt=0, rx=rng.uniform(-5, 5), rz=rng.uniform(-5, 5),
            extra="col")
        placed.setdefault((int(x // 8), int(z // 8)), []).append((x, z, INFO[name]["w"] * s))
        counts["mid" if as_mid else "tall"] += 1
        undergrowth(x, z, s)
    return counts


def undergrowth(x, z, s):
    for _ in range(int(rng.integers(0, 3)) if rng.random() < 0.6 else 0):
        a, r = rng.uniform(0, 6.28), rng.uniform(2.0, 2.0 + 3.0 * s)
        put(pick(FERNS + BUSHES + FLOWERS, [2] * 3 + [1] * 4 + [3, 1, 1]), x + r * math.cos(a), z + r * math.sin(a), "Dress_Inst", axis_scale(rng.uniform(0.9, 1.8)),
            dy=-0.1, tilt=6)
    for names, chance, lo, hi, flat in ((ROOTS, 0.3, 0.9, 1.6, False), (LOGS, 0.1, 0.8, 1.3, False), (STUMPS, 0.07, 0.8, 1.3, False),
                                        (BRANCHES, 0.14, 0.9, 1.5, False)):
        if rng.random() < chance:
            a, r = rng.uniform(0, 6.28), rng.uniform(1.5, 4.5) if names != ROOTS else rng.uniform(0.2, 0.8)
            put(pick(names), x + r * math.cos(a), z + r * math.sin(a), "Dress_Mess", js(rng.uniform(lo, hi), 0.85, 1.2),
                dy=-rng.uniform(0.0, 0.15), tilt=4)


def mess_on_wrecks():
    wrecks = [d for d in dress if d["prefab"] in ("Wreck_Fuselage_Chunk", "Wreck_Cargo_Container", "Wreck_Engine", "Wreck_Wing")]
    for item in wrecks:
        for _ in range(int(rng.integers(1, 3))):
            a, r = rng.uniform(0, 6.28), rng.uniform(0.5, 2.5) * item["scale"][0]
            put("Hive_Tendrils", item["x"] + r * math.cos(a), item["z"] + r * math.sin(a), "Dress_Hive", js(rng.uniform(1.4, 2.4), 0.8, 1.3),
                dy=0.05, tilt=3, extra="align")
        for _ in range(int(rng.integers(1, 3))):
            a, r = rng.uniform(0, 6.28), rng.uniform(0.3, 2.0) * item["scale"][0]
            put(pick(VINES), item["x"] + r * math.cos(a), item["z"] + r * math.sin(a), "Dress_Inst", axis_scale(rng.uniform(1.2, 2.2)),
                dy=rng.uniform(0.0, 0.6), tilt=8)
        for _ in range(int(rng.integers(3, 8))):
            a, r = rng.uniform(0, 6.28), rng.uniform(0.6, 3.2) * item["scale"][0]
            put(pick(TUFTS + TALL_GRASS + FLOWERS), item["x"] + r * math.cos(a), item["z"] + r * math.sin(a), "Dress_Inst",
                axis_scale(rng.uniform(1.1, 1.9)), dy=-0.05, tilt=10)


tree_counts = forest()
mess_on_wrecks()
ground_cover()
tall_patches()
mesh_tris = sum(TRIS.get(d["prefab"], 0) for d in dress if d["group"] in ("Dress_Inst", "Dress_Trees"))
import collections
kinds = collections.Counter(d["prefab"].split("_")[1] if d["prefab"].startswith("Alien_Grass") else d["prefab"] for d in dress if d["group"] in ("Dress_Inst", "Dress_Mess"))
print(dict(kinds))
print("vegetation", tree_counts, "merged tris", mesh_tris, "verts ~", mesh_tris * 3)


INSTANCED = CARPETS + TUFTS + TALL_GRASS + FERNS + BUSHES + FLOWERS + VINES
CELL, VX0, VZ0, VW, VD = 12.0, -460.0, -900.0, 89, 84
INST_XZ = []
SINK = 0.05
FALLBACK = {"w": 1.0, "d": 1.0}
MAX_ALIGN_DEG = 25.0
MAX_SPREAD = 0.45
ALIGN_BLEND = 0.75


def ground_rows(rows):
    xs = np.array([d["x"] for d in rows])
    zs = np.array([d["z"] for d in rows])
    yaw = np.radians([d["ry"] for d in rows])
    sc = np.array([d["scale"] for d in rows])
    half = np.array([[INFO.get(d["prefab"], FALLBACK)["w"], INFO.get(d["prefab"], FALLBACK)["d"]] for d in rows]) * 0.5 * sc[:, [0, 2]] * 1.0
    lowest = samp(NS["H"], xs, zs)
    highest = lowest.copy()
    for ox, oz in ((1, 0), (-1, 0), (0, 1), (0, -1), (0.7, 0.7), (-0.7, 0.7), (0.7, -0.7), (-0.7, -0.7)):
        ring = samp(NS["H"], xs + ox * half[:, 0], zs + oz * half[:, 1])
        lowest = np.minimum(lowest, ring)
        highest = np.maximum(highest, ring)
    fx = (xs - X0) / SXM * (N - 1)
    fz = (zs - Z0) / SZM * (N - 1)
    gx = ndi.map_coordinates(DHDX, [fz, fx], order=1)
    gz = ndi.map_coordinates(DHDZ, [fz, fx], order=1)
    normal = np.stack([-gx, np.ones_like(gx), -gz], 1)
    normal /= np.linalg.norm(normal, axis=1, keepdims=True)
    blend = normal * ALIGN_BLEND + np.array([0, 1, 0]) * (1 - ALIGN_BLEND)
    blend /= np.linalg.norm(blend, axis=1, keepdims=True)
    angle = np.degrees(np.arccos(np.clip(blend[:, 1], -1, 1)))
    shrink = np.minimum(1.0, MAX_ALIGN_DEG / np.maximum(angle, 1e-6))
    blend = np.stack([blend[:, 0] * shrink, np.ones_like(shrink) * 0 + 1.0, blend[:, 2] * shrink], 1)
    blend /= np.linalg.norm(blend, axis=1, keepdims=True)
    local_x = blend[:, 0] * np.cos(yaw) - blend[:, 2] * np.sin(yaw)
    local_z = blend[:, 0] * np.sin(yaw) + blend[:, 2] * np.cos(yaw)
    tilt_z = np.degrees(np.arcsin(np.clip(-local_x, -1, 1)))
    tilt_x = np.degrees(np.arctan2(local_z, blend[:, 1]))
    keep = (highest - lowest) <= MAX_SPREAD
    for i, d in enumerate(rows):
        d["keep"] = bool(keep[i])
        d["y"] = round(float(lowest[i]) - SINK, 2)
        d["rx"] = round(float(np.clip(tilt_x[i] + rng.uniform(-3, 3), -60, 60)), 1)
        d["rz"] = round(float(np.clip(tilt_z[i] + rng.uniform(-3, 3), -60, 60)), 1)
        d["x"], d["z"] = round(d["x"], 2), round(d["z"], 2)
        d["scale"] = [round(v, 3) for v in d["scale"]]
DTYPE = np.dtype([("x", "<f4"), ("y", "<f4"), ("z", "<f4"), ("yaw", "<u2"), ("rx", "i1"), ("rz", "i1"), ("sx", "<u2"),
                  ("sy", "<u2"), ("sz", "<u2")])


def record(d):
    return (d["x"], d["y"], d["z"], int(round((d["ry"] % 360) / 360 * 65536)) % 65536, int(round(d["rx"])), int(round(d["rz"])),
            *[int(round(v * 1000)) for v in d["scale"]])


def cell_of(d):
    cx, cz = int(math.floor((d["x"] - VX0) / CELL)), int(math.floor((d["z"] - VZ0) / CELL))
    return (cx, cz) if 0 <= cx < VW and 0 <= cz < VD else None


def area_name(x, z):
    return AREA_IDS[int(area_of(np.array([x]), np.array([z]))[0][0])]


def write_area(aid, rows):
    cells = {}
    for d in rows:
        cc = cell_of(d)
        if cc is not None:
            cells.setdefault(cc, []).append(d)
    if not cells:
        return 0
    x0, x1 = min(c[0] for c in cells), max(c[0] for c in cells)
    z0, z1 = min(c[1] for c in cells), max(c[1] for c in cells)
    w, dep = x1 - x0 + 1, z1 - z0 + 1
    miny, maxy = np.zeros(w * dep, "<f4"), np.zeros(w * dep, "<f4")
    for (cx, cz), items in cells.items():
        ys = [d["y"] for d in items]
        miny[(cz - z0) * w + cx - x0], maxy[(cz - z0) * w + cx - x0] = min(ys), max(ys)
    blocks = []
    for name in INSTANCED:
        sel = sorted((d for d in rows if d["prefab"] == name and cell_of(d) is not None),
                     key=lambda d: (cell_of(d)[1] - z0) * w + cell_of(d)[0] - x0)
        idx = np.array([(cell_of(d)[1] - z0) * w + cell_of(d)[0] - x0 for d in sel], int)
        rec = np.array([record(d) for d in sel], DTYPE) if sel else np.zeros(0, DTYPE)
        starts = np.searchsorted(idx, np.arange(w * dep + 1)).astype("<i4")
        blocks.append(starts.tobytes() + rec.tobytes())
    with open(os.path.join(HERE, "out", "veg_%s.bytes" % aid), "wb") as handle:
        handle.write(np.array([len(INSTANCED), w, dep], "<i4").tobytes())
        handle.write(np.array([VX0 + x0 * CELL, VZ0 + z0 * CELL, CELL], "<f4").tobytes())
        handle.write(miny.tobytes() + maxy.tobytes())
        for block in blocks:
            handle.write(block)
    return os.path.getsize(os.path.join(HERE, "out", "veg_%s.bytes" % aid))


def write_instances():
    rows = [d for d in dress if d["group"] == "Dress_Inst"] + BASE_ROWS
    dress[:] = [d for d in dress if d["group"] != "Dress_Inst"]
    ground_rows(rows)
    rows = [d for d in rows if d.pop("keep")]
    by_area = {a: [] for a in AREA_IDS}
    for d in rows:
        by_area[area_name(d["x"], d["z"])].append(d)
    INST_XZ.extend((d["x"], d["z"]) for d in rows)
    sizes = {a: write_area(a, by_area[a]) for a in AREA_IDS}
    with open(os.path.join(HERE, "out", "veg_pieces.txt"), "w", newline=chr(10)) as handle:
        handle.write(chr(10).join(INSTANCED) + chr(10))
    counts = collections.Counter(d["prefab"] for d in rows)
    print("instances", len(rows), {a: len(by_area[a]) for a in AREA_IDS}, "bytes", sizes)
    print({k: counts[k] for k in INSTANCED})
    for d in dress:
        if d["group"] in ("Dress_Trees", "Dress_Mess", "Dress_Hive"):
            d["group"] = "Dress_%s_%s" % (area_name(d["x"], d["z"]), d["group"].split("_")[1])
    return len(rows)


instance_count = write_instances()

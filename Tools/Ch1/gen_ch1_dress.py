"""Ch1 stage 2: dense dressing for A1-A4 (reproducible, seeded). Re-runs gen_ch1_place.py for its field/colliders
and appends out/dress.tsv (prefab group x y z rx ry rz sx sy sz extra). Extra tokens joined by ';':
align (tilt to terrain normal), light:r,g,b,range,intensity,flicker, smoke, spark, flat (skip static flag).
Special prefabs: @Light, @Smoke, @Spark. Validates path/spawn clearance against the new blocking pieces."""
import math, os, runpy
import numpy as np
from matplotlib.path import Path as Poly

HERE = os.path.dirname(os.path.abspath(__file__))
NS = runpy.run_path(os.path.join(HERE, "gen_ch1_place.py"))
sample, height_at, blocked, validate = NS["sample"], NS["height_at"], NS["blocked"], NS["validate"]
nearest_on_path, nearest_area, add_box = NS["nearest_on_path"], NS["nearest_area"], NS["BOX"]
D_IN, SLOPE, COLLIDERS, systems, L, AREAS, is_forest = (NS[k] for k in ("D_IN", "SLOPE", "COLLIDERS", "systems", "L", "AREAS", "is_forest"))
inside_box = NS["inside_box"]
rng = np.random.default_rng(777)
DENSITY = 1.6

add_box.update({"Wreck_Fuselage_Chunk": (2.35, 1.9), "Wreck_Cargo_Container": (1.7, 3.25), "Wreck_Panel_A": (1.3, 1.15),
                "Wreck_Panel_B": (1.7, 1.6), "Wreck_Seat": (1.05, 0.8), "Supply_Barrel": (0.35, 0.35),
                "Hive_Pod_Tall": (1.2, 1.25)})
BLOCKING = {"Wreck_Fuselage_Chunk", "Wreck_Cargo_Container", "Wreck_Panel_A", "Wreck_Panel_B", "Wreck_Seat", "Supply_Barrel",
            "Supply_Crate", "Hive_Pod_Tall", "Wreck_Wing", "Wreck_Engine", "Alien_Tree_A", "Alien_Tree_B", "Alien_Tree_C"}
POLY = {a: Poly(np.array(AREAS[a]["outline"], float)) for a in ("A1", "A2", "A3", "A4", "A5", "A6", "A7")}
COVER = [(10, 0), (-10, 0), (0, 14.5), (0, -13.5), (-12, 7), (12, 7), (4.5, 11), (-4.5, 11), (5.7, -4.8), (-12, -3), (4.7, -8),
         (-6, -8), (3, -12), (-4, -12), (11.4, 0), (-8, 1.4), (4, 4), (-4, 5), (1, -6), (1, 4)]
BRANCH = [np.array(b["polyline"], float) for b in L["branches"]]
PROTECT = [p for e in systems["encounters"] for p in e["spawns"] + [e["trigger"]]]
PROTECT += [[s["x"], s["z"]] for s in systems["secrets"]] + [[c["x"], c["z"]] for c in systems["checkpoints"]]
PROTECT += [[c["respawn"][0], c["respawn"][2]] for c in systems["checkpoints"]]
dress = []


def dist_branch(x, z):
    best = 1e9
    for line in BRANCH:
        for i in range(len(line) - 1):
            a, d = line[i], line[i + 1] - line[i]
            t = np.clip(((x - a[0]) * d[0] + (z - a[1]) * d[1]) / (d @ d), 0, 1)
            best = min(best, math.hypot(x - a[0] - t * d[0], z - a[1] - t * d[1]))
    return best


def in_area(aid, x, z, grow=1.0):
    c = np.array(AREAS[aid]["centre"], float)
    return POLY[aid].contains_point(c + (np.array([x, z]) - c) / grow)


def clear_for_block(x, z, margin):
    if math.hypot(x, z) < 25 or nearest_on_path(x, z)[0] < 7.5 or dist_branch(x, z) < 6:
        return False
    if any(math.hypot(x - p[0], z - p[1]) < 9.5 for p in PROTECT):
        return False
    return not blocked(x, z, margin)


def valid(aid, x, z, blocking, margin, grow):
    if not in_area(aid, x, z, grow) or sample(D_IN, x, z) < (4.5 if blocking else 2.5):
        return False
    if sample(SLOPE, x, z) > (22 if blocking else 38):
        return False
    return clear_for_block(x, z, margin) if blocking else True


def path_weight(x, z):
    d = min(nearest_on_path(x, z)[0], dist_branch(x, z))
    return 0.2 + 0.8 * math.exp(-(d / 30.0) ** 2)


def points(aid, count, mode="cluster", weight=None, radius=(5, 12), margin=2.0, blocking=False, grow=1.15, per=7):
    base_weight = weight
    weight = (lambda x, z: path_weight(x, z) * (1.0 if base_weight is None else base_weight(x, z)))
    out, c = [], np.array(AREAS[aid]["centre"], float)
    half = np.array(AREAS[aid]["size"], float) * 0.7
    centres = []
    guard = 0
    while len(centres) < max(1, count // per) and guard < 4000:
        guard += 1
        x, z = c + rng.uniform(-half, half)
        if valid(aid, x, z, False, 0, grow) and (weight is None or rng.random() < weight(x, z)):
            centres.append((x, z, rng.uniform(*radius)))
    guard = 0
    while len(out) < count and guard < count * 80:
        guard += 1
        if mode == "cluster" and rng.random() < 0.82:
            cx, cz, rad = centres[int(rng.integers(0, len(centres)))]
            x, z = cx + rng.normal(0, rad * 0.55), cz + rng.normal(0, rad * 0.55)
        else:
            x, z = c + rng.uniform(-half, half)
        if weight is not None and rng.random() > weight(x, z):
            continue
        if valid(aid, x, z, blocking, margin, grow):
            out.append((x, z))
            if blocking:
                pass
    return out


def put(prefab, x, z, group, scale, dy=0.0, tilt=0.0, ry=None, extra="-", rx=None, rz=None):
    sc = scale if isinstance(scale, (list, tuple)) else [scale] * 3
    item = {"prefab": prefab, "group": group, "x": round(float(x), 2), "y": round(height_at(x, z) + dy, 2),
            "z": round(float(z), 2), "rx": round(float(rng.uniform(-tilt, tilt) if rx is None else rx), 1),
            "ry": round(float(rng.uniform(0, 360) if ry is None else ry), 1),
            "rz": round(float(rng.uniform(-tilt, tilt) if rz is None else rz), 1),
            "scale": [round(float(v), 3) for v in sc]}
    item["extra"] = extra
    dress.append(item)
    if prefab in BLOCKING and prefab in add_box:
        COLLIDERS.append(item)
    return item


def js(base=1.0, lo=0.85, hi=1.2):
    return [base * rng.uniform(lo, hi) for _ in range(3)]


def lay(aid, prefab, count, group, mode="cluster", weight=None, radius=(5, 12), base=1.0, lo=0.85, hi=1.2, dy=(-0.15, 0.0),
        tilt=4.0, extra="-", grow=1.15, per=7, margin=2.0, uniform_scale=False):
    blocking = prefab in BLOCKING
    count = count if blocking else int(count * DENSITY)
    for x, z in points(aid, count, mode, weight, radius, margin, blocking, grow, per):
        s = rng.uniform(lo, hi) * base
        sc = [s, s * rng.uniform(0.9, 1.15), s * rng.uniform(0.9, 1.1)] if uniform_scale else js(base, lo, hi)
        put(prefab, x, z, group, sc, dy=rng.uniform(*dy), tilt=tilt, extra=extra)


def wanted(aid, prefab, count, group, **kw):
    lay(aid, prefab, int(round(count)), group, **kw)


def fan(origin, dir_deg, length):
    d = np.array([math.cos(math.radians(dir_deg)), math.sin(math.radians(dir_deg))])

    def weight(x, z):
        v = np.array([x, z]) - np.array(origin)
        t = float(v @ d)
        lateral = abs(float(v[0] * d[1] - v[1] * d[0]))
        return float(np.clip(math.exp(-max(t, 0) / length) * math.exp(-(lateral / (0.5 * (t + 25))) ** 2) + 0.07, 0, 1))
    return weight


def rocks(aid, groups, scale=1.0):
    for name, n in groups.items():
        wanted(aid, name, n * scale, "Dress_%s_Rocks" % aid, radius=(4, 11), dy=(-0.25, -0.02), tilt=7, lo=0.6, hi=1.5, per=9)


def ground_detail(aid, patches, pebbles, bones, shrubs):
    for name, n in patches.items():
        lay(aid, name, int(n * 1.4), "Dress_%s_Ground" % aid, radius=(6, 16), lo=0.22, hi=0.6, dy=(0.03, 0.07), tilt=0, extra="align", per=4)
    for name, n in pebbles.items():
        lay(aid, name, n, "Dress_%s_Ground" % aid, radius=(3, 9), lo=0.7, hi=1.8, dy=(-0.02, 0.03), tilt=2, extra="align", per=6)
    for name, n in bones.items():
        lay(aid, name, n, "Dress_%s_Ground" % aid, radius=(4, 10), lo=0.8, hi=1.4, dy=(-0.05, 0.02), tilt=3, extra="align", per=3)
    for name, n in shrubs.items():
        lay(aid, name, n, "Dress_%s_Veg" % aid, radius=(4, 12), lo=0.7, hi=1.5, dy=(-0.1, 0.0), tilt=5, per=5)


def smoke_at(aid, x, z, scale=1.0, puffs=4):
    put("Smoke_Column_Base", x, z, "Dress_%s_Fx" % aid, js(scale * 1.2, 0.8, 1.2), dy=0.05, tilt=2, extra="smoke")
    for _ in range(puffs):
        a, r = rng.uniform(0, 6.28), rng.uniform(0.8, 3.0) * scale
        put(["Smoke_Puff_A", "Smoke_Puff_B", "Smoke_Puff_C"][int(rng.integers(0, 3))], x + r * math.cos(a), z + r * math.sin(a),
            "Dress_%s_Fx" % aid, js(rng.uniform(0.7, 1.6) * scale), dy=rng.uniform(0.1, 0.7), tilt=12)


def sparks_on_cables(aid, count):
    cables = [d for d in dress if d["prefab"] == "Wreck_Cable_Pile" and d["group"].startswith("Dress_%s" % aid)]
    for item in [cables[int(i)] for i in rng.permutation(len(cables))[:count]]:
        put("@Spark", item["x"], item["z"], "Dress_%s_Fx" % aid, 1.0, dy=0.6, extra="spark")


def lamp(aid, x, z, colour, rng_m, intensity, flicker=1, height=3.0, lift=0.0):
    put("@Light", x, z, "Dress_%s_Fx" % aid, 1.0, dy=height + lift, extra="light:%s,%s,%s,%s,%s,%d" % (*colour, rng_m, intensity, flicker))


def floodlights(aid, count, weight=None):
    for x, z in points(aid, count, "uniform", weight, margin=1.0, blocking=True, grow=1.0):
        it = put("Floodlight_Post", x, z, "Dress_%s_Fx" % aid, js(1.0, 0.95, 1.1), dy=-0.1, tilt=7)
        lamp(aid, x, z, (1.0, 0.72, 0.4) if rng.random() < 0.6 else (0.7, 0.85, 1.0), 13, 1.4, 1, 3.4)


def wreckage(aid, counts, weight, upright_wings=False):
    g = "Dress_%s_Wreck" % aid
    for name, n in counts.items():
        if name == "Wreck_Wing" and upright_wings:
            for x, z in points(aid, n, "cluster", weight, (6, 16), 3.5, True, 1.15, 5):
                put(name, x, z, g, js(1.1, 0.75, 1.25), dy=rng.uniform(0.2, 1.6), ry=rng.uniform(0, 360),
                    rx=rng.uniform(-8, 8), rz=rng.choice([-1, 1]) * rng.uniform(55, 86))
            continue
        lay(aid, name, n, g, weight=weight, radius=(4, 12), lo=0.85, hi=1.2, dy=(-0.45, 0.0) if name.startswith("Wreck_") else (-0.08, 0.0),
            tilt=9 if name.startswith("Wreck_") else 5, per=5, margin=2.6 if name in BLOCKING else 1.0)


def critters(aid, counts):
    for name, n in counts.items():
        for x, z in points(aid, n, "cluster", None, (4, 9), 0, False, 1.0, 3):
            lift = {"Critter_Floater": rng.uniform(0.8, 1.6), "Critter_Flyer": rng.uniform(11, 15)}.get(name, 0.05)
            put(name, x, z, "Dress_%s_Critters" % aid, js(1.0, 0.9, 1.15), dy=lift, extra="-")


def outcrops(aid, count, group):
    for x, z in points(aid, count, "uniform", None, margin=3.0, blocking=True, grow=1.0):
        s = rng.uniform(1.6, 3.4)
        put(["Cliff_Low_A", "Cliff_Low_B"][int(rng.integers(0, 2))], x, z, group, [s * rng.uniform(0.85, 1.2), s * rng.uniform(0.6, 1.3),
                                                                          s * rng.uniform(0.85, 1.2)], dy=-rng.uniform(0.1, 0.5), tilt=8)
        for _ in range(int(rng.integers(3, 8))):
            a, r = rng.uniform(0, 6.28), rng.uniform(2.0, 2.2 * s + 2)
            put(["Rock_Small_A", "Rock_Small_B", "Rock_Small_C"][int(rng.integers(0, 3))], x + r * math.cos(a), z + r * math.sin(a), group,
                js(rng.uniform(1.2, 3.0), 0.7, 1.4), dy=-rng.uniform(0.05, 0.4), tilt=12)


def big_wrecks(aid, count):
    for x, z in points(aid, count, "uniform", None, margin=4.0, blocking=True, grow=1.0):
        name = ["Wreck_Fuselage_Chunk", "Wreck_Cargo_Container", "Wreck_Panel_B"][int(rng.integers(0, 3))]
        put(name, x, z, "Dress_%s_Wreck" % aid, js(rng.uniform(1.7, 2.6), 0.85, 1.2), dy=-rng.uniform(0.4, 1.0), tilt=11)


def build():
    east = fan((0, 0), -20, 55)
    wreckage("A1", {"Wreck_Fuselage_Chunk": 8, "Wreck_Wing": 3, "Wreck_Cargo_Container": 4, "Wreck_Engine": 1, "Wreck_Seat": 4,
                    "Wreck_Panel_A": 18, "Wreck_Panel_B": 18, "Wreck_Cable_Pile": 10, "Supply_Crate": 6, "Supply_Barrel": 5,
                    "Debris_Scrap_A": 30, "Debris_Scrap_B": 30}, east)
    rocks("A1", {"Rock_Small_A": 40, "Rock_Small_B": 30, "Rock_Small_C": 22})
    ground_detail("A1", {"Ground_Patch_A": 10, "Ground_Patch_B": 8}, {"Pebbles_Cluster": 40}, {"Bones_Small": 4},
                  {"Dead_Shrub_A": 14, "Dead_Shrub_B": 14})
    for sx, sz, sc in ((6, 9, 1.0), (-7, -10, 0.8), (11, -9, 0.9), (-12, 6, 0.7), (26, -14, 1.0)):
        smoke_at("A1", sx, sz, sc, 3)
    lamp("A1", 2, 5, (1.0, 0.35, 0.2), 14, 2.6, 1, 3.0)
    lamp("A1", 8, -6, (0.2, 0.9, 1.0), 10, 1.6, 1, 2.5)
    floodlights("A1", 2, fan((0, 0), -20, 40))
    sparks_on_cables("A1", 3)

    wreckage("A2", {"Wreck_Wing": 16, "Wreck_Fuselage_Chunk": 7, "Wreck_Engine": 3, "Wreck_Cargo_Container": 5, "Wreck_Seat": 3,
                    "Wreck_Panel_A": 20, "Wreck_Panel_B": 20, "Wreck_Cable_Pile": 8, "Supply_Crate": 4, "Supply_Barrel": 4,
                    "Debris_Scrap_A": 40, "Debris_Scrap_B": 40}, None, upright_wings=True)
    rocks("A2", {"Rock_Small_A": 50, "Rock_Small_B": 40, "Rock_Small_C": 24})
    ground_detail("A2", {"Ground_Patch_A": 10, "Ground_Patch_C": 10}, {"Pebbles_Cluster": 40}, {"Bones_Small": 6},
                  {"Dead_Shrub_A": 18, "Dead_Shrub_B": 18})
    for engine in [d for d in dress if d["prefab"] == "Wreck_Engine" and d["group"] == "Dress_A2_Wreck"]:
        lamp("A2", engine["x"], engine["z"], (1.0, 0.45, 0.15), 11, 2.2, 1, 1.0)
        smoke_at("A2", engine["x"], engine["z"], 0.8, 2)
    floodlights("A2", 4)
    sparks_on_cables("A2", 4)

    wreckage("A3", {"Wreck_Engine": 3, "Wreck_Fuselage_Chunk": 6, "Wreck_Panel_A": 16, "Wreck_Panel_B": 14, "Wreck_Cable_Pile": 8,
                    "Wreck_Cargo_Container": 3, "Supply_Barrel": 8, "Debris_Scrap_A": 30, "Debris_Scrap_B": 30},
             fan((345, -195), 0, 40))
    rocks("A3", {"Rock_Small_A": 40, "Rock_Small_B": 36, "Rock_Small_C": 20})
    ground_detail("A3", {"Ground_Patch_A": 10, "Ground_Patch_B": 10, "Ground_Patch_C": 6}, {"Pebbles_Cluster": 30},
                  {"Bones_Small": 4}, {"Dead_Shrub_A": 8, "Dead_Shrub_B": 8})
    for engine in [d for d in dress if d["prefab"] == "Wreck_Engine" and d["group"] == "Dress_A3_Wreck"]:
        lamp("A3", engine["x"], engine["z"], (1.0, 0.4, 0.12), 12, 2.4, 1, 1.2)
        smoke_at("A3", engine["x"], engine["z"], 1.0, 3)
    for sx, sz, sc in ((345, -195, 3.0), (333, -187, 1.8), (354, -206, 1.5)):
        put("@Smoke", sx, sz, "Dress_A3_Fx", 1.0, dy=1.0, extra="smoke")
    lamp("A3", 345, -195, (1.0, 0.4, 0.1), 22, 3.2, 1, 4.0)
    lay("A3", "Spore_Vent", 4, "Dress_A3_Veg", radius=(8, 16), dy=(-0.1, 0), per=2)
    lay("A3", "Hive_Tendrils", 2, "Dress_A3_Veg", radius=(5, 8), dy=(-0.05, 0.02), per=1, extra="align")
    floodlights("A3", 2)
    sparks_on_cables("A3", 3)

    forest = lambda x, z: 1.0 if is_forest("A4", x, z) else 0.18
    lay("A4", "Hive_Egg_Cluster", 8, "Dress_A4_Hive", weight=forest, radius=(4, 8), dy=(-0.1, 0), per=3, extra="align")
    lay("A4", "Hive_Tendrils", 6, "Dress_A4_Hive", weight=forest, radius=(4, 8), dy=(-0.05, 0.02), per=2, extra="align")
    lay("A4", "Hive_Pod_Tall", 4, "Dress_A4_Hive", weight=forest, radius=(4, 8), dy=(-0.2, 0), per=2)
    lay("A4", "Spore_Vent", 6, "Dress_A4_Hive", weight=forest, radius=(6, 12), dy=(-0.1, 0), per=2)
    rocks("A4", {"Rock_Small_A": 30, "Rock_Small_B": 24})
    ground_detail("A4", {"Ground_Patch_B": 8, "Ground_Patch_C": 8}, {"Pebbles_Cluster": 20}, {"Bones_Small": 6}, {"Dead_Shrub_B": 8})
    lay("A4", "Wreck_Panel_B", 4, "Dress_A4_Wreck", radius=(4, 8), lo=0.85, hi=1.1, dy=(-0.4, 0), tilt=9, per=2, margin=2.6)
    for pod in [d for d in dress if d["prefab"] == "Hive_Pod_Tall"]:
        lamp("A4", pod["x"], pod["z"], (0.3, 1.0, 0.6), 12, 1.8, 0, 2.5)
    floodlights("A4", 1)
    for aid in ("A1", "A2", "A3", "A4"):
        outcrops(aid, 7, "Dress_%s_Rocks" % aid)
        big_wrecks(aid, 3 if aid != "A4" else 1)

    rocks("A5", {"Rock_Small_A": 40, "Rock_Small_B": 36, "Rock_Small_C": 20})
    ground_detail("A5", {"Ground_Patch_A": 10, "Ground_Patch_B": 8}, {"Pebbles_Cluster": 40}, {"Bones_Small": 40},
                  {"Dead_Shrub_A": 12, "Dead_Shrub_B": 12})
    outcrops("A5", 9, "Dress_A5_Rocks")
    lay("A5", "Spore_Vent", 5, "Dress_A5_Hive", radius=(8, 14), dy=(-0.1, 0), per=2)
    lay("A5", "Hive_Tendrils", 5, "Dress_A5_Hive", radius=(5, 9), dy=(-0.05, 0.02), per=2, extra="align")
    lay("A5", "Hive_Egg_Cluster", 6, "Dress_A5_Hive", radius=(4, 8), dy=(-0.1, 0), per=3, extra="align")
    wreckage("A5", {"Wreck_Panel_A": 6, "Wreck_Cable_Pile": 4, "Debris_Scrap_A": 14}, None)
    floodlights("A5", 1)

    rocks("A6", {"Rock_Small_A": 50, "Rock_Small_B": 40, "Rock_Small_C": 30})
    ground_detail("A6", {"Ground_Patch_A": 8, "Ground_Patch_C": 8}, {"Pebbles_Cluster": 40}, {"Bones_Small": 6},
                  {"Dead_Shrub_A": 14, "Dead_Shrub_B": 14})
    outcrops("A6", 12, "Dress_A6_Rocks")
    wreckage("A6", {"Wreck_Panel_A": 8, "Wreck_Panel_B": 6, "Wreck_Cable_Pile": 4, "Supply_Crate": 4, "Debris_Scrap_A": 20,
                    "Debris_Scrap_B": 20}, None)
    floodlights("A6", 2)

    rocks("A7", {"Rock_Small_A": 40, "Rock_Small_B": 30, "Rock_Small_C": 24})
    ground_detail("A7", {"Ground_Patch_A": 8, "Ground_Patch_B": 6}, {"Pebbles_Cluster": 36}, {"Bones_Small": 4},
                  {"Dead_Shrub_A": 10, "Dead_Shrub_B": 10})
    outcrops("A7", 10, "Dress_A7_Rocks")
    wreckage("A7", {"Wreck_Fuselage_Chunk": 3, "Wreck_Wing": 4, "Wreck_Panel_A": 14, "Wreck_Panel_B": 14, "Wreck_Cable_Pile": 6,
                    "Supply_Crate": 5, "Supply_Barrel": 5, "Debris_Scrap_A": 24, "Debris_Scrap_B": 24}, None, upright_wings=True)
    for engine in [d for d in dress if d["prefab"] == "Wreck_Fuselage_Chunk" and d["group"] == "Dress_A7_Wreck"][:2]:
        smoke_at("A7", engine["x"], engine["z"], 0.8, 2)
    floodlights("A7", 4)
    sparks_on_cables("A7", 3)
    sparks_on_cables("A6", 2)

    for name, n, aid in (("Critter_Skitter", 6, "A1"), ("Critter_Floater", 6, "A1"), ("Critter_Flyer", 6, "A1"),
                         ("Critter_Skitter", 8, "A2"), ("Critter_Floater", 8, "A2"), ("Critter_Flyer", 8, "A2"),
                         ("Critter_Skitter", 6, "A3"), ("Critter_Floater", 4, "A3"), ("Critter_Flyer", 6, "A3"),
                         ("Critter_Skitter", 10, "A4"), ("Critter_Floater", 14, "A4"), ("Critter_Flyer", 6, "A4"),
                         ("Critter_Skitter", 8, "A5"), ("Critter_Flyer", 6, "A5"), ("Critter_Skitter", 6, "A6"),
                         ("Critter_Flyer", 6, "A6"), ("Critter_Skitter", 6, "A7"), ("Critter_Flyer", 6, "A7")):
        critters(aid, {name: n})


build()
VEG = runpy.run_path(os.path.join(HERE, "gen_ch1_veg.py"), init_globals=dict(globals()))
problems = validate(systems)
print("dress items", len(dress), "problems", len(problems))
for pr in problems[:40]:
    print(pr)
groups = {}
for it in dress:
    groups[it["group"]] = groups.get(it["group"], 0) + 1
print(groups)
with open(os.path.join(HERE, "out", "dress.tsv"), "w", newline="\n") as handle:
    for it in dress:
        handle.write("\t".join(str(v) for v in (it["prefab"], it["group"], it["x"], it["y"], it["z"], it["rx"], it["ry"], it["rz"],
                                               *it["scale"], it["extra"])) + "\n")

from scipy import ndimage as _ndi

_base = os.path.join(HERE, "out", "splat_base.raw")
_cur = os.path.join(HERE, "out", "splat.raw")
if not os.path.exists(_base):
    import shutil
    shutil.copyfile(_cur, _base)
_w = np.fromfile(_base, "<f4").reshape(512, 512, 4).copy()
_dens = np.zeros((512, 512))
for it in dress:
    if it["group"] == "Dress_Trees":
        _xi = int((it["x"] - NS["X0"]) / NS["SX"] * 512)
        _zi = int((it["z"] - NS["Z0"]) / NS["SZ"] * 512)
        if 0 <= _xi < 512 and 0 <= _zi < 512:
            _dens[_zi, _xi] += 3.0
for _x, _z in VEG["INST_XZ"]:
    _xi = int((_x - NS["X0"]) / NS["SX"] * 512)
    _zi = int((_z - NS["Z0"]) / NS["SZ"] * 512)
    if 0 <= _xi < 512 and 0 <= _zi < 512:
        _dens[_zi, _xi] += 1.0
_dens = _ndi.gaussian_filter(_dens, 5.0)
_moss = np.clip(_dens / 3.0, 0, 1) * (1 - _w[..., 2]) * 0.95
_moss = _ndi.gaussian_filter(_moss, 1.5)
_w[..., 1] = np.maximum(_w[..., 1], _moss)
_w[..., 0] *= 1 - _moss
_w[..., 3] *= 1 - _moss
_w /= np.maximum(_w.sum(-1, keepdims=True), 1e-4)
_w.astype("<f4").tofile(_cur)
print("moss coverage", float((_moss > 0.4).mean()))

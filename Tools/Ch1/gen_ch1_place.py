"""Ch1 placements (stage 1): needs out/field.npz from gen_ch1_map.py. Writes out/placements.json + previews.
Imperfection rules (ART_SPEC.md): seeded random yaw/tilt/per-axis scale, wavy broken boundaries, clusters, no grids."""
import json, math, os
import numpy as np
from scipy import ndimage as ndi
from contourpy import contour_generator

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")
L = json.load(open("D:/game/AlienLastStand/Docs/Ch1_Layout.json"))
F = np.load(os.path.join(OUT, "field.npz"))
H, INSIDE, D_IN, D_OUT, D_MAIN, S_MAIN, SLOPE = (F[k] for k in ("H", "INSIDE", "D_IN", "D_OUT", "D_MAIN", "S_MAIN", "SLOPE"))
N = 1025
X0, Z0, SX, SZ = -720.0, -960.0, 1440.0, 1340.0
XS = X0 + np.arange(N) * SX / (N - 1)
ZS = Z0 + np.arange(N) * SZ / (N - 1)
rng = np.random.default_rng(1234)
P = np.array(L["mainPath"]["polyline"], float)
SEGLEN = np.hypot(*np.diff(P, axis=0).T)
CUM = np.concatenate([[0], np.cumsum(SEGLEN)])
AREAS = {a["id"]: a for a in L["areas"]}
AREA_ORDER = ["A1", "A2", "A3", "A4", "A5", "A6", "A7"]
SDF = D_IN - D_OUT


def sample(arr, x, z):
    fx = (x - X0) / SX * (N - 1)
    fz = (z - Z0) / SZ * (N - 1)
    return float(ndi.map_coordinates(arr, [[fz], [fx]], order=1)[0])


def height_at(x, z):
    return sample(H, x, z)


def main_point(s):
    i = min(np.searchsorted(CUM, s, side="right") - 1, len(P) - 2)
    t = (s - CUM[i]) / SEGLEN[i]
    return P[i] + (P[i + 1] - P[i]) * t


def main_dir(s):
    i = min(np.searchsorted(CUM, s, side="right") - 1, len(P) - 2)
    d = P[i + 1] - P[i]
    return d / np.hypot(*d)


def nearest_on_path(x, z):
    best, bs = 1e9, 0
    for i in range(len(P) - 1):
        a, d = P[i], P[i + 1] - P[i]
        t = np.clip(((x - a[0]) * d[0] + (z - a[1]) * d[1]) / (d @ d), 0, 1)
        dist = math.hypot(x - (a[0] + t * d[0]), z - (a[1] + t * d[1]))
        if dist < best:
            best, bs = dist, CUM[i] + t * SEGLEN[i]
    return best, bs


def rough_noise_1d(count, scale):
    v = ndi.gaussian_filter1d(rng.standard_normal(count), scale, mode="wrap")
    return v / (v.std() + 1e-9)


KIT = "Assets/Prefabs/Art/CraterKit/"
BOX = {"Cliff_Wall_Straight_A": (2.0, 2.0), "Cliff_Wall_Straight_B": (4.0, 2.1), "Cliff_Low_A": (2.0, 1.0),
       "Rock_Spire_Tall": (3.9, 3.8), "Alien_Tree_A": (1.2, 1.2), "Alien_Tree_B": (2.0, 1.6), "Alien_Tree_C": (1.5, 1.7),
       "Alien_Skeleton_Big": (7.6, 3.6), "Wreck_Wing": (4.2, 1.9), "Wreck_Engine": (2.3, 1.5),
       "Signal_Beacon_Tower": (1.7, 1.6), "Checkpoint_Workbench": (1.6, 0.5), "Supply_Crate": (0.5, 0.5)}
COLLIDERS = []
items = []


def tilt(deg):
    return float(rng.uniform(-deg, deg))


def add(prefab, x, z, ry=None, scale=1.0, group="Misc", dy=0.0, rx=0.0, rz=0.0):
    if ry is None:
        ry = rng.uniform(0, 360)
    sc = scale if isinstance(scale, (list, tuple)) else [scale] * 3
    item = {"prefab": prefab, "group": group, "x": round(float(x), 2), "y": round(height_at(x, z) + dy, 2),
            "z": round(float(z), 2), "rx": round(rx, 1), "ry": round(float(ry), 1), "rz": round(rz, 1),
            "scale": [round(float(v), 3) for v in sc]}
    items.append(item)
    if prefab in BOX:
        COLLIDERS.append(item)
    return item


def jscale(base=1.0, lo=0.85, hi=1.2):
    return [base * rng.uniform(lo, hi) for _ in range(3)]


def inside_box(item, x, z, margin):
    hx, hz = BOX[item["prefab"]]
    sx, _, sz = item["scale"]
    a = math.radians(item["ry"])
    dx, dz = x - item["x"], z - item["z"]
    lx = dx * math.cos(a) - dz * math.sin(a)
    lz = dx * math.sin(a) + dz * math.cos(a)
    return abs(lx) < hx * sx + margin and abs(lz) < hz * sz + margin


def blocked(x, z, margin):
    return [c for c in COLLIDERS if abs(c["x"] - x) < 60 and abs(c["z"] - z) < 60 and inside_box(c, x, z, margin)]


def outward(x, z):
    e = 2.0
    gx = (sample(SDF, x + e, z) - sample(SDF, x - e, z)) / (2 * e)
    gz = (sample(SDF, x, z + e) - sample(SDF, x, z - e)) / (2 * e)
    n = math.hypot(gx, gz) + 1e-9
    return -gx / n, -gz / n


def contours():
    return [line for line in contour_generator(XS, ZS, SDF).lines(0.0) if len(line) > 20]


def arclen(line):
    return np.concatenate([[0], np.cumsum(np.hypot(*np.diff(line, axis=0).T))])


def nearest_area(x, z):
    best, bid = 1e9, None
    for aid in AREA_ORDER:
        d = math.hypot(x - AREAS[aid]["centre"][0], z - AREAS[aid]["centre"][1])
        if d < best:
            best, bid = d, aid
    return bid, best


def is_forest(aid, x, z):
    if aid == "A4":
        return x < 258 or z > -470
    return aid == "A5" and (z < -705 or x > 125)


def exit_gap_zone(x, z):
    d, s = nearest_on_path(x, z)
    return s > 2030 and d < 40


def place_boundary():
    for line in contours():
        d = arclen(line)
        wobble = rough_noise_1d(int(d[-1] / 8) + 8, 3.0)
        height_noise = rough_noise_1d(int(d[-1] / 8) + 8, 2.5)
        pos = rng.uniform(0, 6)
        while pos < d[-1]:
            x, z = np.interp(pos, d, line[:, 0]), np.interp(pos, d, line[:, 1])
            k = int(pos / 8) % len(wobble)
            ox, oz = outward(x, z)
            yaw = math.degrees(math.atan2(ox, oz))
            if exit_gap_zone(x, z):
                pos += rng.uniform(5, 9)
                continue
            step = rng.uniform(7.0, 13.0)
            if rng.random() > 0.1:
                place_cliff(x, z, ox, oz, yaw, wobble[k], height_noise[k])
            if rng.random() < 0.55:
                place_scree(x, z, ox, oz)
            pos += step


def place_cliff(x, z, ox, oz, yaw, sway, hnoise):
    name = ["Cliff_Wall_Straight_A", "Cliff_Wall_Straight_B", "Cliff_Wall_Straight_B", "Cliff_Wall_Corner_Out"][int(rng.integers(0, 4))]
    rows = 2 if rng.random() < 0.6 else 1
    for row in range(rows):
        sy = max(1.3, 2.6 + hnoise * 1.1 + rng.uniform(-0.5, 0.9) + row * rng.uniform(0.6, 1.6))
        sc = [rng.uniform(1.3, 2.3), sy, rng.uniform(1.1, 2.0)]
        back = 2.1 * sc[2] + 0.4 + sway * 1.4 + row * rng.uniform(3.5, 7.0)
        add(name, x + ox * back, z + oz * back, yaw + tilt(12 + 12 * row), sc, "Boundary_Cliffs",
            dy=-rng.uniform(0.15, 0.45) * sy * 2.0 + row * rng.uniform(0.5, 2.5), rx=tilt(3), rz=tilt(5))


def place_scree(x, z, ox, oz):
    for _ in range(int(rng.integers(1, 4))):
        off = rng.uniform(-1.2, 3.5)
        name = ["Cliff_Low_A", "Cliff_Low_B", "Rock_Small_A", "Rock_Small_B", "Rock_Small_C"][int(rng.integers(0, 5))]
        big = name.startswith("Cliff")
        add(name, x + ox * off + rng.uniform(-3, 3), z + oz * off + rng.uniform(-3, 3), None,
            jscale(rng.uniform(1.3, 2.8) if big else rng.uniform(1.0, 2.6), 0.7, 1.4), "Boundary_Rubble",
            dy=-rng.uniform(0.1, 0.5), rx=tilt(14), rz=tilt(14))


def place_spires():
    lines = contours()
    for aid, count in {"A1": 5, "A2": 12, "A3": 6, "A4": 5, "A5": 6, "A6": 12, "A7": 12}.items():
        tries = 0
        placed = 0
        while placed < count and tries < 400:
            tries += 1
            line = lines[int(rng.integers(0, len(lines)))]
            x, z = line[int(rng.integers(0, len(line)))]
            a2, dist = nearest_area(x, z)
            dpath, s = nearest_on_path(x, z)
            if a2 != aid or dist > 110 or dpath < 52 or s > 2030:
                continue
            ox, oz = outward(x, z)
            off = rng.uniform(4, 14)
            add("Rock_Spire_Tall", x + ox * off, z + oz * off, None, [rng.uniform(1.0, 2.0), rng.uniform(1.0, 2.4),
                                                                      rng.uniform(1.0, 2.0)],
                "Boundary_Spires", dy=-rng.uniform(0.5, 3.0), rx=tilt(5), rz=tilt(6))
            placed += 1


def place_backdrop():
    placed = 0
    while placed < 150:
        x, z = rng.uniform(X0 + 60, X0 + SX - 60), rng.uniform(Z0 + 60, Z0 + SZ - 60)
        if not 18 < sample(D_OUT, x, z) < 230 or sample(H, x, z) < 25:
            continue
        pick = rng.random()
        if pick < 0.4:
            add("Rock_Spire_Tall", x, z, None, [rng.uniform(2.0, 4.0), rng.uniform(2.5, 6.0), rng.uniform(2.0, 4.0)],
                "Backdrop_Peaks", dy=-rng.uniform(1, 5), rx=tilt(7), rz=tilt(7))
        elif pick < 0.7:
            add(["Backdrop_Mesa_A", "Backdrop_Mesa_B"][int(rng.integers(0, 2))], x, z, None, jscale(rng.uniform(0.7, 1.5), 0.8, 1.3),
                "Backdrop_Peaks", dy=-rng.uniform(2, 8), rx=tilt(5), rz=tilt(5))
        else:
            add("Backdrop_Cliff_Ring_Segment", x, z, None, jscale(rng.uniform(2.0, 3.8), 0.8, 1.3), "Backdrop_Peaks",
                dy=-rng.uniform(1, 6), rx=tilt(10), rz=tilt(10))
        placed += 1


def perp(direction):
    return np.array([-direction[1], direction[0]])


def place_landmarks():
    add("Rock_Spire_Tall", 146, -4, 20, [2.2, 2.8, 2.0], "Landmarks", dy=-1.0, rz=9, rx=-3)
    add("Wreck_Wing", 150, 18, 100, jscale(3.8, 0.9, 1.1), "Landmarks", dy=26, rz=78, rx=4)
    add("Wreck_Engine", 345, -195, 35, jscale(5.0, 0.9, 1.1), "Landmarks", dy=-2.4, rx=8, rz=-10)
    for dx, dz, sc in ((0, 0, 3.0), (-12, 8, 1.8), (9, -11, 1.5)):
        add("Smoke_Column_Base", 345 + dx, -195 + dz, None, sc, "Landmarks", dy=0.1)
    tree = add("Alien_Tree_B", 219, -548, 200, [4.6, 5.6, 4.8], "Landmarks", dy=-0.4, rz=3)
    tree["light"] = {"color": [0.3, 1.0, 0.7], "range": 50, "intensity": 3.5}
    skeleton_centre = np.array([78.0, -568.0])
    axis = np.array([0.93, 0.37])
    for k in range(-1, 3):
        pos = skeleton_centre + axis * k * 30 + perp(axis) * rng.uniform(-5, 5)
        add("Alien_Skeleton_Big", pos[0], pos[1], math.degrees(math.atan2(-axis[1], axis[0])) + tilt(14) + 180 * (k % 2),
            [rng.uniform(3.0, 3.5), rng.uniform(3.0, 3.8), rng.uniform(3.0, 3.5)], "Landmarks",
            dy=-rng.uniform(0.2, 1.2), rx=tilt(3), rz=tilt(3))
    wp = P[16]
    gate = perp(((P[16] - P[15]) / np.hypot(*(P[16] - P[15])) + (P[17] - P[16]) / np.hypot(*(P[17] - P[16]))) / 2)
    gate = gate / np.hypot(*gate)
    for side, width in ((1, 17.0), (-1, 19.5)):
        pos = wp + gate * side * width
        add("Rock_Spire_Tall", pos[0], pos[1], None, [rng.uniform(2.0, 2.5), rng.uniform(2.4, 3.2), rng.uniform(2.0, 2.5)],
            "Landmarks", dy=-1.0, rx=tilt(4), rz=tilt(5))
    add("Signal_Beacon_Tower", -298, -292, 30, [2.6, 2.9, 2.6], "Landmarks", dy=-0.3, rz=2)
    for pos in ((-158, -108), (-161, -80), (-157, -48), (-160, -22)):
        add("Floodlight_Post", pos[0] + rng.uniform(-3, 3), pos[1] + rng.uniform(-4, 4), 90 + tilt(25),
            jscale(1.0, 0.95, 1.1), "Landmarks", dy=-0.1, rx=tilt(6), rz=tilt(8))


def place_exit_gap():
    for s0 in np.arange(2052, 2098, 7.5):
        s = s0 + rng.uniform(-1.5, 1.5)
        pos, direction = main_point(s), main_dir(s)
        yaw = math.degrees(math.atan2(direction[0], direction[1])) + 90
        for side in (1, -1):
            lateral = side * (4.2 + rng.uniform(-0.2, 0.5))
            q = pos + perp(direction) * lateral
            add("Cliff_Wall_Straight_B", q[0], q[1], yaw + (180 if side < 0 else 0) + tilt(5),
                [rng.uniform(0.95, 1.1), rng.uniform(1.0, 1.5), rng.uniform(0.95, 1.1)], "ExitGap",
                dy=-rng.uniform(0.2, 0.8), rx=tilt(3), rz=tilt(3))
    end = main_point(2112)
    d = main_dir(2100)
    for off in (-3.0, 0.0, 3.0):
        q = end + d * 9 + perp(d) * off
        add("Cliff_Wall_Straight_A", q[0], q[1], math.degrees(math.atan2(d[0], d[1])) + 90 + tilt(10),
            [1.0, rng.uniform(1.2, 1.5), 1.0], "ExitGap", dy=-0.5)


def place_systems():
    out = {"zones": [], "encounters": [], "checkpoints": [], "secrets": [], "exit": None}
    for nav in L["navGrids"]:
        out["zones"].append({"id": "Zone_" + nav["area"], "centre": nav["centre"], "half": nav["halfExtents"]})
    area_nav = {n["area"]: n["centre"] for n in L["navGrids"]}
    for enc in L["encounters"]:
        points = []
        for spawn in enc["spawns"]:
            for _ in range(spawn["count"]):
                a, r = rng.uniform(0, 2 * math.pi), rng.uniform(0, 2.2)
                points.append([round(spawn["pos"][0] + r * math.cos(a), 2), round(spawn["pos"][1] + r * math.sin(a), 2)])
        interval = 1.2 if enc["id"] == "E1" else (0.6 if enc["count"] <= 8 else (0.5 if enc["count"] <= 20 else 0.4))
        out["encounters"].append({"id": enc["id"], "navCentre": area_nav[enc["area"]], "trigger": enc["trigger"],
                                  "radius": enc["triggerRadius"], "count": enc["count"], "interval": interval,
                                  "spawns": points})
    for cp in L["checkpoints"]:
        x, z = (-10.0, 9.0) if cp["id"] == "CP0" else cp["pos"]
        dist, s = nearest_on_path(x, z)
        near = main_point(s)
        toward = near - np.array([x, z])
        toward = toward / (np.hypot(*toward) + 1e-9)
        rx, rz = x + toward[0] * 3.2, z + toward[1] * 3.2
        out["checkpoints"].append({"id": cp["id"], "x": x, "z": z, "y": round(height_at(x, z), 2),
                                   "yaw": round(math.degrees(math.atan2(toward[0], toward[1])), 1),
                                   "respawn": [round(rx, 2), round(height_at(rx, rz) + 0.15, 2), round(rz, 2)]})
        post = np.array([x, z]) + perp(toward) * 4.5
        add("Floodlight_Post", post[0], post[1], math.degrees(math.atan2(toward[0], toward[1])) + tilt(15),
            1.0, "Checkpoints", dy=-0.05, rx=tilt(3), rz=tilt(4))
    prefab = {"black_box": "Black_Box", "memory_shard": "Memory_Shard", "ember": "Ember_Orb", "scrap_cache": "Supply_Crate"}
    for sec in L["secrets"]:
        x, z = sec["pos"]
        out["secrets"].append({"id": sec["id"], "prefab": prefab[sec["type"]], "x": x, "z": z,
                               "y": round(height_at(x, z), 2)})
    end = main_point(2112)
    out["exit"] = {"x": round(float(end[0]), 2), "z": round(float(end[1]), 2), "y": round(height_at(end[0], end[1]), 2)}
    return out


def validate(systems):
    problems = []
    for s in np.arange(0, 2112, 2.0):
        q = main_point(s)
        hit = blocked(q[0], q[1], 1.2)
        if hit:
            problems.append(("path", round(float(s)), hit[0]["prefab"], hit[0]["x"], hit[0]["z"]))
    def check(label, x, z, margin=1.6):
        hit = blocked(x, z, margin)
        if hit:
            problems.append((label, x, z, hit[0]["prefab"], hit[0]["x"], hit[0]["z"]))
        if sample(D_IN, x, z) < 1.5 or sample(SLOPE, x, z) > 30:
            problems.append((label, "not walkable", x, z, round(sample(D_IN, x, z), 1), round(sample(SLOPE, x, z), 1)))
    for enc in systems["encounters"]:
        check(enc["id"] + "_trigger", *enc["trigger"])
        for pos in enc["spawns"]:
            check(enc["id"] + "_spawn", *pos, margin=1.0)
    for cp in systems["checkpoints"]:
        check(cp["id"], cp["x"], cp["z"], 3.2)
        check(cp["id"] + "_respawn", cp["respawn"][0], cp["respawn"][2])
    for sec in systems["secrets"]:
        check(sec["id"], sec["x"], sec["z"])
    slopes = [sample(SLOPE, *main_point(s)) for s in np.arange(0, 2112, 2.0)]
    print("max path slope deg", round(max(slopes), 1))
    return problems


place_landmarks()
place_exit_gap()
systems = place_systems()
place_boundary()
place_spires()
place_backdrop()
def nudge_inward(x, z):
    for _ in range(12):
        if sample(D_IN, x, z) >= 3.5 and sample(SLOPE, x, z) < 25:
            break
        ox, oz = outward(x, z)
        x, z = x - ox * 1.0, z - oz * 1.0
    return round(x, 2), round(z, 2)


def settle(sys_data):
    for enc in sys_data["encounters"]:
        enc["spawns"] = [list(nudge_inward(*p)) for p in enc["spawns"]]
    for sec in sys_data["secrets"]:
        sec["x"], sec["z"] = nudge_inward(sec["x"], sec["z"])
        sec["y"] = round(height_at(sec["x"], sec["z"]), 2)
    protected = [p for e in sys_data["encounters"] for p in e["spawns"] + [e["trigger"]]]
    protected += [[s["x"], s["z"]] for s in sys_data["secrets"]]
    protected += [[c["x"], c["z"]] for c in sys_data["checkpoints"]]
    for item in list(items):
        if item["prefab"] in BOX and item["group"].startswith("Boundary") and any(inside_box(item, p[0], p[1], 3.0) for p in protected):
            items.remove(item)
            COLLIDERS.remove(item)


settle(systems)
problems = validate(systems)
print("problems", len(problems))
for pr in problems[:60]:
    print(pr)
groups = {}
for it in items:
    groups[it["group"]] = groups.get(it["group"], 0) + 1
print(groups, "total", len(items))
json.dump({"items": items, "systems": systems}, open(os.path.join(OUT, "placements.json"), "w"))



def write_tsv():
    with open(os.path.join(OUT, "items.tsv"), "w", newline="\n") as handle:
        for it in items:
            light = ",".join(str(v) for v in (it["light"]["color"] + [it["light"]["range"], it["light"]["intensity"]])) if "light" in it else "-"
            handle.write("\t".join(str(v) for v in (it["prefab"], it["group"], it["x"], it["y"], it["z"], it["rx"], it["ry"],
                                                   it["rz"], *it["scale"], light)) + "\n")
    with open(os.path.join(OUT, "systems.tsv"), "w", newline="\n") as handle:
        for z in systems["zones"]:
            handle.write("\t".join(str(v) for v in ("Z", z["id"], *z["centre"], *z["half"])) + "\n")
        for e in systems["encounters"]:
            spawns = ";".join("%s,%s" % (p[0], p[1]) for p in e["spawns"])
            handle.write("\t".join(str(v) for v in ("E", e["id"], *e["navCentre"], *e["trigger"], e["radius"], e["count"],
                                                   e["interval"], spawns)) + "\n")
        for c in systems["checkpoints"]:
            handle.write("\t".join(str(v) for v in ("C", c["id"], c["x"], c["y"], c["z"], c["yaw"], *c["respawn"])) + "\n")
        for s in systems["secrets"]:
            handle.write("\t".join(str(v) for v in ("S", s["id"], s["prefab"], s["x"], s["y"], s["z"])) + "\n")
        x = systems["exit"]
        handle.write("\t".join(str(v) for v in ("X", x["x"], x["y"], x["z"])) + "\n")


write_tsv()

import json
import shutil
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw
from scipy.ndimage import distance_transform_edt, gaussian_filter

from features import CHAPTER_FEATURES


ROOT = Path(__file__).resolve().parents[2]
OUTPUT = ROOT / "Builds" / "Campaign"
EXPORT = ROOT.parent / "tools" / "blender" / "export"
KITS = ("CanyonKit", "MarshKit", "DesertKit", "HiveKit", "IceKit", "LabKit", "FinaleKit")
NAMES = ("WhisperingCanyon", "SporeMarsh", "GlassDesert", "HiveTunnels", "IceOutpost", "SunkenLab", "LastLight")
GRID_SIZE = 513
HEIGHT_RANGE = 192
HEIGHT_BASE = -48
CAVE_OFFSET = 470


def measure(points):
    points = np.asarray(points, dtype=float)
    lengths = np.linalg.norm(np.diff(points, axis=0), axis=1)
    return points, np.concatenate(([0.0], np.cumsum(lengths)))


def closest(points, chain, xx, zz):
    distance_squared = np.full(np.broadcast_shapes(np.shape(xx), np.shape(zz)), np.inf)
    along = np.zeros_like(distance_squared)
    for start, end, length, origin in zip(points[:-1], points[1:], np.diff(chain), chain[:-1]):
        if length < 0.001:
            continue
        direction = (end - start) / length
        step = np.clip((xx - start[0]) * direction[0] + (zz - start[1]) * direction[1], 0, length)
        side = (xx - start[0] - step * direction[0]) ** 2 + (zz - start[1] - step * direction[1]) ** 2
        use = side < distance_squared
        distance_squared = np.minimum(distance_squared, side)
        along = np.where(use, origin + step, along)
    return np.sqrt(distance_squared), along


def shifted(point, area):
    return [point[0] + (CAVE_OFFSET if area in {"C1", "C2"} else 0), point[1]]


def route(layout, chapter):
    points, along = measure(layout["mainPath"]["polyline"])
    length = layout["mainPath"]["lengthM"]
    if chapter != 8:
        return points, along, along * length / along[-1]
    total = along[-1]
    distances = np.unique(np.concatenate((along, np.linspace(0, total, 400))))
    game_distances = distances * length / total
    offset = CAVE_OFFSET * np.clip((game_distances - 1577) / 90, 0, 1)
    expanded = np.column_stack((
        np.interp(distances, along, points[:, 0]) + offset,
        np.interp(distances, along, points[:, 1]),
    ))
    positions, geometry_distances = measure(expanded)
    return positions, geometry_distances, game_distances


def terrain(layout, chapter):
    points, path_distance, authored = route(layout, chapter)
    areas = [np.array([shifted(pos, area["id"]) for pos in area["outline"]]) for area in layout["areas"]]
    routes = layout["branches"] + [layout["optionalLoop"]]
    if "exitThroat" in layout:
        throat = layout["exitThroat"]
        routes.append({"polyline": throat["polyline"], "capsuleRadiusM": throat["widthM"] * 0.5})
    bounds = np.concatenate([points, *areas, *(np.array(branch["polyline"]) for branch in routes)])
    low, high = bounds.min(axis=0) - 155, bounds.max(axis=0) + 155
    size = high - low
    xs = np.linspace(low[0], high[0], GRID_SIZE)
    zs = np.linspace(low[1], high[1], GRID_SIZE)
    xx, zz = np.meshgrid(xs, zs)
    distance, along = closest(points, path_distance, xx, zz)
    profile = layout["mainPath"]["groundHeightProfile"]
    height = np.interp(
        np.interp(along, path_distance, authored),
        [point["s"] for point in profile],
        [point["y"] for point in profile],
    )
    radius = layout["playableRegion"]["mainCapsuleRadiusM"]
    interior = distance <= radius
    outlines = Image.new("1", (GRID_SIZE, GRID_SIZE))
    draw = ImageDraw.Draw(outlines)
    for outline in areas:
        pixels = (outline - low) / size * (GRID_SIZE - 1)
        draw.polygon([tuple(pos) for pos in pixels], fill=1)
    interior |= np.asarray(outlines)
    for branch in routes:
        branch_points, branch_along = measure(branch["polyline"])
        branch_width = branch.get("capsuleRadiusM", 20)
        interior |= closest(branch_points, branch_along, xx, zz)[0] <= branch_width
    outside = distance_transform_edt(~interior, sampling=size[::-1] / (GRID_SIZE - 1))
    noise = np.random.default_rng(chapter).standard_normal(height.shape)
    noise = gaussian_filter(noise, 2.1)
    noise /= noise.std()
    cliffs = 32 * np.clip(outside / 29, 0, 1)
    cliffs += 7 * np.sin(xx * 0.06) * np.cos(zz * 0.049) * np.clip(outside / 25, 0, 1)
    ground = gaussian_filter(height + cliffs + noise * (0.13 + np.minimum(outside * 0.09, 2.2)), 1.0)
    return low, size, ground, points, path_distance


def vector(point, height=0):
    return {"x": float(point[0]), "y": float(height), "z": float(point[1])}


def read_models(kit):
    models = {item.stem.casefold(): item for item in (ROOT / "Assets/Models/CraterKit").rglob("*.fbx")}
    models.update({item.stem.casefold(): item for item in (EXPORT / kit).rglob("*.fbx")})
    return models


def model_path(source, kit):
    if source.is_relative_to(ROOT):
        return source.relative_to(ROOT).as_posix()
    asset = Path("Assets", "Models", "StoryKits", kit, source.relative_to(EXPORT / kit))
    destination = ROOT / asset
    if not destination.exists() or destination.read_bytes() != source.read_bytes():
        destination.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, destination)
    return asset.as_posix()


def props(area, models, kit, points, path_distance, rng):
    center = np.array(shifted(area["centre"], area["id"]))
    size = np.array(area["size"])
    placement = []
    missing = []
    protected = ("checkpoint", "workbench", "ember", "power_cell", "keycard", "secre", "memory",
                 "door", "broken_end", "bridge_metal", "ramps", "floor_tile", "water_plane", "ceiling",
                 "kai_body", "lyra_npc", "lyra_photo", "rescue_", "withered", "searchlight_beam", "floodlight_rig")
    for name, count in area["dressing"].items():
        key = name.casefold()
        if not isinstance(count, int) or count < 1 or any(marker in key for marker in protected):
            continue
        source = models.get(key)
        if source is None:
            missing.append(name)
            continue
        samples = min(count, 22)
        angles = rng.uniform(0, 2 * np.pi, samples * 2)
        spread = np.sqrt(rng.uniform(0.08, 0.88, len(angles)))
        offsets = np.column_stack((np.cos(angles), np.sin(angles))) * spread[:, None] * size * 0.5
        candidates = center + offsets
        distance = closest(points, path_distance, candidates[:, 0], candidates[:, 1])[0]
        clearance = 18 if any(text in key for text in ("wall", "giant", "wreck", "pillar", "boulder", "spire")) else 6
        selected = candidates[distance > clearance][:samples]
        if not len(selected):
            continue
        path = model_path(source, kit)
        for position in selected:
            placement.append({
                "asset": path,
                "position": vector(position),
                "yaw": float(rng.uniform(0, 360)),
                "scale": float(rng.uniform(0.89, 1.12)),
            })
    return placement, missing


def area_specs(layout, kit, points, distances, rng):
    models = read_models(kit)
    result = []
    missing = set()
    for area in layout["areas"]:
        dressing, absent = props(area, models, kit, points, distances, rng)
        missing.update(absent)
        outline = np.array([shifted(pos, area["id"]) for pos in area["outline"]])
        lower, size = outline.min(axis=0), np.ptp(outline, axis=0)
        result.append({
            "id": area["id"],
            "label": area["name"],
            "bounds": {"x": lower[0], "y": lower[1], "z": size[0], "w": size[1]},
            "props": dressing,
        })
    return result, sorted(missing)


def markers(layout, chapter):
    entries = []
    for checkpoint in layout["checkpoints"]:
        entries.append(marker(checkpoint, "checkpoint"))
    for encounter in layout["encounters"]:
        entries.append(zone(encounter, chapter))
    if "bossEncounter" in layout:
        boss = layout["bossEncounter"]
        entries.append(marker(boss, "boss", boss["trigger"], boss.get("r", 24), 1, [boss["trigger"]]))
    for secret in layout["secrets"]:
        if secret["type"] not in {"ember", "scrap_cache"}:
            continue
        if chapter == 8 and not secret.get("area") and secret.get("pos") in (
            layout["bossArena"]["heart"]["pos"], layout["descent"]["centre"]
        ):
            secret = dict(secret, area="C2")
        entries.append(marker(secret, secret["type"]))
    for beat in layout["storyBeats"]:
        area = beat.get("area", "C2" if chapter == 8 and beat.get("pathS", 0) >= 1874 else "")
        entries.append(marker(dict(beat, area=area), "story", radius=12))
    return entries


def marker(item, kind, position=None, radius=4, count=0, spawns=()):
    area = item.get("area", "")
    return {
        "id": item["id"],
        "kind": kind,
        "area": area,
        "label": item.get("name", item.get("text", item["id"])),
        "position": vector(shifted(position if position is not None else item["pos"], area)),
        "radius": radius,
        "count": count,
        "spawns": [vector(shifted(point, area)) for point in spawns],
    }


def zone(encounter, chapter):
    is_boss = encounter.get("boss") or chapter >= 7 and encounter["name"] in ("The Rememberer", "Heart of the Hive")
    places = [spawn["pos"] for spawn in encounter.get("spawns", [])]
    result = marker(
        encounter, "boss" if is_boss else "encounter", encounter["trigger"],
        encounter.get("triggerRadius", 18), encounter.get("count", 8), places,
    )
    result["schedule"] = [
        wave["tS"] + index * 0.37
        for wave in encounter.get("waves", [])
        for index in range(sum(quantity for quantity in wave["mix"].values() if isinstance(quantity, int)))
    ]
    result["duration"] = 480 if result["schedule"] else 0
    if encounter.get("waves"):
        result["enemyKinds"] = [
            name for wave in encounter["waves"] for name, count in wave["mix"].items()
            if isinstance(count, int) for _ in range(count)
        ]
    elif all("enemy" in spawn for spawn in encounter.get("spawns", [])):
        result["enemyKinds"] = [
            spawn["enemy"] for spawn in encounter.get("spawns", [])
            for _ in range(spawn.get("count", 1) if isinstance(spawn.get("count", 1), int) else 1)
        ]
    else:
        result["enemyKinds"] = [
            name for name, count in encounter["mix"].items() if isinstance(count, int) for _ in range(count)
        ]
    return result


def unity_fields(value):
    if isinstance(value, list):
        return [unity_fields(item) for item in value]
    if isinstance(value, dict) and set(value) not in ({"x", "y", "z"}, {"x", "y", "z", "w"}):
        return {"_" + key: unity_fields(field) for key, field in value.items()}
    return value


def prepare(chapter, kit, name):
    source = ROOT / "Docs" / f"Ch{chapter}_Layout.json"
    layout = json.loads(source.read_text(encoding="utf-8-sig"))
    low, size, heights, points, distances = terrain(layout, chapter)
    areas, missing = area_specs(layout, kit, points, distances, np.random.default_rng(chapter * 181))
    exit_point = layout.get("bossArena", {}).get("exit")
    exit_point = exit_point.get("pos", points[-1]) if isinstance(exit_point, dict) else points[-1]
    mechanics = list(CHAPTER_FEATURES[chapter - 2](layout))
    models = read_models(kit)
    for feature in mechanics:
        asset_name = feature.pop("modelName")
        source_model = models.get(asset_name.casefold())
        existing = ROOT / "Assets" / "Models" / asset_name / f"{asset_name}.fbx"
        feature["asset"] = model_path(source_model, kit) if source_model else (
            existing.relative_to(ROOT).as_posix() if asset_name and existing.is_file() else ""
        )
    scene = {
        "scene": f"Ch{chapter}_{name}",
        "index": chapter,
        "label": layout["meta"]["chapter"],
        "origin": vector(low, HEIGHT_BASE),
        "size": vector(size, HEIGHT_RANGE),
        "start": vector(points[0]),
        "exit": vector(exit_point),
        "resolution": GRID_SIZE,
        "areas": areas,
        "markers": markers(layout, chapter),
        "features": mechanics,
    }
    (OUTPUT / f"Ch{chapter}.json").write_text(json.dumps(unity_fields(scene), ensure_ascii=False), encoding="utf-8")
    ((heights - HEIGHT_BASE) / HEIGHT_RANGE).clip(0, 1).astype("<f4").tofile(OUTPUT / f"Ch{chapter}.raw")
    print(f"{scene['scene']}: {len(areas)} areas, {sum(len(area['props']) for area in areas)} props, "
          f"{len(scene['markers'])} markers, {len(mechanics)} chapter features, "
          f"{len(missing)} dressing names without matching FBX")
    (OUTPUT / f"Ch{chapter}-unmatched.txt").write_text("\n".join(missing), encoding="utf-8")


if __name__ == "__main__":
    OUTPUT.mkdir(parents=True, exist_ok=True)
    for index, (kit, scene_name) in enumerate(zip(KITS, NAMES), start=2):
        prepare(index, kit, scene_name)

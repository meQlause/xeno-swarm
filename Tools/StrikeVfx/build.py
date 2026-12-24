"""Builds the enemy attack effects: textures, materials, meshes, stamp prefabs, projectiles and StrikeLook assets,
then links every alien and boss move. Usage: python Tools/StrikeVfx/build.py [project_dir].
Rerunning overwrites these assets, also after edits in Unity."""
import math
import pathlib
import re
import struct
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1]))
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1] / "ShotVfx"))
import particles  # noqa: E402
import unity_yaml as unity  # noqa: E402

import looks  # noqa: E402
import meshes  # noqa: E402
import strike_effects as effects  # noqa: E402
import strike_textures  # noqa: E402
from make_strike_sfx import STRIKE_SOUNDS, file_name  # noqa: E402

ROOT = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else pathlib.Path(__file__).resolve().parents[2])
TEXTURES, MATERIALS = "Assets/VFX/Textures/", "Assets/VFX/Materials/"
PREFABS, MESHES = "Assets/VFX/Prefabs/Strikes/", "Assets/VFX/Meshes/Strikes/"
LOOKS, GLOBS = "Assets/Data/Enemies/Strikes/", "Assets/Prefabs/Enemies/"
SFX, SOUNDS = "Assets/Audio/SFX/", "Assets/Data/Audio/"
SCRIPTS, KEYWORDS = "Assets/Scripts/Enemies/", "ALS.Enemies::ALS.Enemies."
BLANK_META_TAIL = "  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
SHEET = "VFX_StrikeSheet"
WARNING_BOOST, FILL_BOOST, SHADER_CELLS = 1.35, 1.0, 14

SHEET_MATERIALS = {
    "add": ("Strike_Sheet_Add", "Add_Ring_White", SHEET, 2.2),
    "alpha": ("Strike_Sheet_Alpha", "Alpha_Smoke_White", SHEET, 1),
    "ribbon": ("Strike_Ribbon", "Alpha_Smoke_White", None, 1.5),
    "solid": ("Strike_Solid", "Solid_Rock", None, 1),
}
EXISTING_MATERIALS = {"spark": "Add_Spark_White", "ring": "Add_Ring_White"}
EFFECT_FIELDS = ("gather", "tell", "strike", "flourish", "wake")
NUMBER_FIELDS = {"gatherForward": 0, "gatherHeight": 1, "strikeForward": 0, "strikeHeight": 0, "spacing": 1.6,
                 "sweepSeconds": 0.2, "contactSeconds": 0}


def write(path, text):
    target = ROOT / path
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(text, newline="\n")


def read(path):
    return (ROOT / path).read_text()


def read_guid(path):
    return re.search(r"^guid: (\w+)", read(path + ".meta"), re.M).group(1)


def write_meta(path, importer):
    write(path + ".meta", f"fileFormatVersion: 2\nguid: {unity.guid_for(path)}\n" + importer + BLANK_META_TAIL)


def folder_meta(path):
    write_meta(path.rstrip("/"), "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n")


def prefab_meta(path):
    write_meta(path, "PrefabImporter:\n  externalObjects: {}\n")


def native_meta(path, main):
    write_meta(path, f"NativeFormatImporter:\n  externalObjects: {{}}\n  mainObjectFileID: {main}\n")


def keep_out_of_lfs(folder, names):
    listed = read(folder + ".gitattributes").splitlines()
    rules = [f"{name} -filter -diff -merge -text" for name in names]
    write(folder + ".gitattributes", "\n".join(listed + [rule for rule in rules if rule not in listed]) + "\n")


def build_textures():
    strike_textures.build(ROOT / TEXTURES)
    source = read(TEXTURES + "VFX_Glow.png.meta")
    names = [SHEET] + ["VFX_" + name for name in strike_textures.MARKINGS]
    for name in names:
        path = f"{TEXTURES}{name}.png"
        write(path + ".meta", re.sub(r"^guid: \w+", "guid: " + unity.guid_for(path), source, flags=re.M))
    keep_out_of_lfs(TEXTURES, [name + ".png" for name in names])


def with_texture(text, texture):
    link = "{fileID: 0}"
    if texture:
        link = f"{{fileID: 2800000, guid: {unity.guid_for(f'{TEXTURES}{texture}.png')}, type: 3}}"
    return re.sub(r"(_BaseMap:\n\s+m_Texture: )\{.*\}", lambda found: found.group(1) + link, text)


def write_material(name, base, texture, boost):
    text = read(f"{MATERIALS}{base}.mat").replace(f"m_Name: {base}", f"m_Name: {name}")
    color = f"{{r: {boost}, g: {boost}, b: {boost}, a: 1}}"
    text = re.sub(r"(- _(?:Base)?Color: )\{.*\}", r"\g<1>" + color, with_texture(text, texture))
    write(f"{MATERIALS}{name}.mat", text.replace("_Cull: 2", "_Cull: 0"))
    native_meta(f"{MATERIALS}{name}.mat", 2100000)


def build_materials():
    for spec in SHEET_MATERIALS.values():
        write_material(*spec)
    for name in strike_textures.MARKINGS:
        if name != "Danger_Exposed":
            write_material(name, "BossWarning", "VFX_" + name, FILL_BOOST if "Fill" in name else WARNING_BOOST)
    exposed = f"{MATERIALS}BossExposed.mat"
    write(exposed, with_texture(read(exposed), "VFX_Danger_Exposed"))


def new_material_ref(name):
    return unity.asset_ref(unity.guid_for(f"{MATERIALS}{name}.mat"), 2100000, 2)


def material_ref(key):
    if key in EXISTING_MATERIALS:
        return unity.asset_ref(read_guid(f"{MATERIALS}{EXISTING_MATERIALS[key]}.mat"), 2100000, 2)
    return new_material_ref(SHEET_MATERIALS[key][0])


def vertex_bytes(points, normals, colors):
    data = b""
    for point, normal, color in zip(points.reshape(-1, 3), normals.reshape(-1, 3), colors.reshape(-1, colors.shape[-1])):
        shade = [min(1.0, max(0.0, float(value))) for value in color] + [1.0] * (4 - len(color))
        data += struct.pack("<6f4B", *point, *normal, *(round(value * 255) for value in shade))
    return data


def mesh_text(name, template):
    points, normals, colors = meshes.MESHES[name]()
    flat = points.reshape(-1, 3)
    count = len(flat)
    middle, extent = (flat.max(0) + flat.min(0)) / 2, (flat.max(0) - flat.min(0)) / 2
    vertices = vertex_bytes(points, normals, colors)
    indices = b"".join(struct.pack("<H", index) for index in range(count))
    box = [f"{{x: {row[0]:.6g}, y: {row[1]:.6g}, z: {row[2]:.6g}}}" for row in (middle, extent)]
    text = template.replace("m_Name: StompDisc", f"m_Name: {name}")
    text = re.sub(r"indexCount: \d+", f"indexCount: {count}", text)
    text = re.sub(r"(vertexCount|m_VertexCount): \d+", rf"\g<1>: {count}", text)
    text = re.sub(r"m_Center: .*", f"m_Center: {box[0]}", text)
    text = re.sub(r"m_Extent: .*", f"m_Extent: {box[1]}", text)
    text = re.sub(r"m_IndexBuffer: .*", f"m_IndexBuffer: {indices.hex()}y", text)
    channels = ["    - stream: 0\n      offset: %d\n      format: %d\n      dimension: %d\n" % spec for spec in (
        [(0, 0, 3), (12, 0, 3), (0, 0, 0), (24, 2, 4)] + [(0, 0, 0)] * (SHADER_CELLS - 4))]
    text = re.sub(r"(    m_Channels:\n)(    - stream: 0\n(?:      .*\n){3})+", lambda found: found.group(1) + "".join(channels), text)
    text = re.sub(r"m_DataSize: \d+", f"m_DataSize: {len(vertices)}", text)
    return re.sub(r"_typelessdata: .*", f"_typelessdata: {vertices.hex()}", text)


def build_meshes():
    folder_meta("Assets/VFX/Meshes")
    folder_meta(MESHES)
    template = read(GLOBS + "StompDisc.asset")
    for name in meshes.MESHES:
        write(f"{MESHES}{name}.asset", mesh_text(name, template))
        native_meta(f"{MESHES}{name}.asset", 4300000)


def mesh_ref(name):
    return unity.asset_ref(unity.guid_for(f"{MESHES}{name}.asset"), 4300000, 2)


def capacity(layer, fills_area):
    """Room for every stamp of one attack. Small bursts are stamped many times over an area; large ones only once or twice."""
    if "cap" in layer:
        return layer["cap"]
    life = layer["life"][1] if isinstance(layer["life"], tuple) else layer["life"]
    burst = layer.get("n", 0)
    stamps = burst * (100 if fills_area else 14) if burst <= 4 else burst * 4
    return int(min(160, max(8, stamps + layer.get("r", 0) * life * 1.5)))


def turn_in_space(system, layer):
    initial, spin = system["InitialModule"], system["RotationModule"]
    lean = 0 if layer.get("turns") else math.radians(layer.get("lean", 0))
    initial["rotation3D"] = 1
    particles.set_range(initial["startRotationX"], (-lean, lean))
    particles.set_range(initial["startRotationY"], (0.0, 0.0 if layer.get("turns") else 2 * math.pi))
    particles.set_range(initial["startRotation"], (-lean, lean))
    if "spin" in layer:
        spin["separateAxes"] = 1
        particles.set_range(spin["x"], tuple(math.radians(speed) for speed in layer["spin"]))
        particles.set_range(spin["y"], 0)
        particles.set_range(spin["curve"], 0)


def system_of(template, owner, layer, emits):
    kind, amount, radius = layer.get("shape", ("none", 0, 0))
    values = {**layer, "shape": (kind, amount, radius), "rate": layer.get("r", 0) if emits else 0, "awake": True}
    system = particles.build_system(template, owner, values)
    system["cullingMode"] = 0 if emits else 3
    if layer.get("mode") == "mesh":
        turn_in_space(system, layer)
    return system


def renderer_of(template, owner, layer):
    is_mesh = layer.get("mode") == "mesh"
    plain = {**layer, "mode": "billboard"} if is_mesh else layer
    renderer = particles.build_renderer(template, owner, plain, material_ref(layer["material"]))
    if is_mesh:
        renderer.update({"m_RenderMode": 4, "m_RenderAlignment": 1, "m_EnableGPUInstancing": 0, "m_Mesh": mesh_ref(layer["mesh"])})
    return renderer


def layer_documents(path, template, layer, father, emits):
    ids = {part: unity.file_id(path, layer["name"] + part) for part in ("go", "tr", "ps", "psr")}
    parts = [ids["tr"], ids["ps"], ids["psr"]]
    body = unity.transform(ids["go"], father, [], (0, layer.get("lift", 0), 0))
    return (unity.document(1, ids["go"], "GameObject", unity.game_object(layer["name"], parts))
            + unity.document(4, ids["tr"], "Transform", body)
            + unity.document(198, ids["ps"], "ParticleSystem", system_of(template[198], ids["go"], layer, emits))
            + unity.document(199, ids["psr"], "ParticleSystemRenderer", renderer_of(template[199], ids["go"], layer)))


def stamp_ref(name):
    path = f"{PREFABS}{name}.prefab"
    return unity.asset_ref(unity.guid_for(path), unity.file_id(path, "script"), 3)


def area_effects():
    marked = [spec for spec in looks.BOSS_LOOKS.values() if "marking" in spec]
    return {spec.get(field) for spec in marked for field in ("strike", "tell")}


def build_effects(template):
    folder_meta(PREFABS)
    script, areas = read_guid(SCRIPTS + "Strike/StampEffect.cs"), area_effects()
    for name, layers in effects.EFFECTS.items():
        path = f"{PREFABS}{name}.prefab"
        owner, root, stamp = (unity.file_id(path, part) for part in ("go", "tr", "script"))
        layers = [{**layer, "cap": capacity(layer, name in areas)} for layer in layers]
        fields = {"_layers": [{
            "_system": {"fileID": unity.file_id(path, layer["name"] + "ps")}, "_burst": float(layer.get("n", 0)),
            "_rate": float(layer.get("r", 0)), "_turnsWithHeading": int(layer.get("turns", False)),
            "_tilt": float(layer.get("tilt", 0))} for layer in layers]}
        children = [unity.file_id(path, layer["name"] + "tr") for layer in layers]
        text = unity.document(1, owner, "GameObject", unity.game_object(name, [root, stamp]))
        text += unity.document(4, root, "Transform", unity.transform(owner, 0, children))
        text += unity.document(114, stamp, "MonoBehaviour",
                               unity.behaviour(script, KEYWORDS + "StampEffect", fields, owner))
        text += "".join(layer_documents(path, template, layer, root, False) for layer in layers)
        write(path, unity.HEADER + text)
        prefab_meta(path)


def sound_index(name):
    body = re.search(r"enum StrikeSound\s*\{(.*?)\}", read(SCRIPTS + "Strike/StrikeSound.cs"), re.S).group(1)
    return [entry.strip() for entry in body.split(",") if entry.strip()].index(name)


def splash_fields(spec):
    return {"_splash": stamp_ref(spec["splash"]), "_splashSound": sound_index(spec["sound"])}


def mesh_body(path, father, spec):
    ids = {part: unity.file_id(path, "Body" + part) for part in ("go", "tr", "filter", "renderer")}
    size = spec["scale"]
    place = unity.transform(ids["go"], father, [])
    place["m_LocalScale"] = {"x": size, "y": size, "z": size}
    head = {**unity.object_head(), "m_GameObject": {"fileID": ids["go"]}}
    shown = {**head, "m_Enabled": 1, "m_CastShadows": 0, "m_ReceiveShadows": 0, "m_DynamicOccludee": 1,
             "m_LightProbeUsage": 0, "m_ReflectionProbeUsage": 0, "m_Materials": [material_ref("solid")]}
    return ids["tr"], (
        unity.document(1, ids["go"], "GameObject", unity.game_object("Body", [ids["tr"], ids["filter"], ids["renderer"]]))
        + unity.document(4, ids["tr"], "Transform", place)
        + unity.document(33, ids["filter"], "MeshFilter", {**head, "m_Mesh": mesh_ref(spec["model"])})
        + unity.document(23, ids["renderer"], "MeshRenderer", shown))


def new_glob(name, spec, template):
    path = f"{GLOBS}{name}.prefab"
    owner, root, script = (unity.file_id(path, part) for part in ("go", "tr", "script"))
    children, text = [unity.file_id(path, layer["name"] + "tr") for layer in spec["trail"]], ""
    if spec["model"] in meshes.MESHES:
        body, text = mesh_body(path, root, spec)
        children.insert(0, body)
    text += "".join(layer_documents(path, template, {**layer, "cap": 48}, root, True) for layer in spec["trail"])
    behaviour = unity.behaviour(read_guid(SCRIPTS + "Boss/AcidGlob.cs"), KEYWORDS + "AcidGlob", splash_fields(spec), owner)
    write(path, unity.HEADER
          + unity.document(1, owner, "GameObject", unity.game_object(name, [root, script]))
          + unity.document(4, root, "Transform", unity.transform(owner, 0, children))
          + unity.document(114, script, "MonoBehaviour", behaviour) + text)
    prefab_meta(path)


def dress_acid_glob(spec, template):
    path = GLOBS + "AcidGlob.prefab"
    parts = re.split(r"(?=^--- !u!)", read(path), flags=re.M)
    added = {str(unity.file_id(path, layer["name"] + part)) for layer in spec["trail"] for part in ("go", "tr", "ps", "psr")}
    parts = [part for part in parts if not any(part.startswith(f"--- !u!{kind} &{anchor}\n") for kind in (1, 4, 198, 199)
                                               for anchor in added)]
    text = "".join(parts)
    root = re.search(r"^--- !u!4 &(\d+)\nTransform:", text, re.M).group(1)
    text = re.sub(r"  - \{fileID: (\d+)\}\n", lambda found: "" if found.group(1) in added else found.group(0), text)
    links = "".join(f"  - {{fileID: {unity.file_id(path, layer['name'] + 'tr')}}}\n" for layer in spec["trail"])
    text = text.replace("  m_Father: {fileID: 0}\n", links + "  m_Father: {fileID: 0}\n", 1)
    text = re.sub(r"  _splash.*\n", "", text)
    fields = "\n".join(unity.emit(splash_fields(spec), 2)) + "\n"
    text = re.sub(r"(  m_EditorClassIdentifier: .*AcidGlob\n)", lambda found: found.group(1) + fields, text)
    text += "".join(layer_documents(path, template, {**layer, "cap": 48}, int(root), True) for layer in spec["trail"])
    write(path, text)


def build_globs(template):
    for name, spec in effects.GLOBS.items():
        if spec["model"] == "acid":
            dress_acid_glob(spec, template)
        else:
            new_glob(name, spec, template)


def prefab_root(path, name):
    parts = re.split(r"(?=^--- !u!)", read(path), flags=re.M)
    found = [next(part for part in parts if part.startswith(f"--- !u!{kind} ") and f"  {mark}\n" in part)
             for kind, mark in ((1, f"m_Name: {name}"), (4, "m_Father: {fileID: 0}"))]
    return [int(re.search(r"&(\d+)", part).group(1)) for part in found]


def build_clouds(template):
    """Clouds that linger where a Sporeling burst. The root keeps its ids, because XenoCrawler.asset links to it."""
    for name, layers in effects.CLOUDS.items():
        path = f"{GLOBS}{name}.prefab"
        owner, root = prefab_root(path, name)
        children = [unity.file_id(path, layer["name"] + "tr") for layer in layers]
        text = unity.document(1, owner, "GameObject", unity.game_object(name, [root]))
        text += unity.document(4, root, "Transform", unity.transform(owner, 0, children))
        for layer in layers:
            bursts = {"burst": layer["n"]} if "n" in layer else {}
            once = {**layer, **bursts, "cap": 16, "loops": False, "world": False}
            text += "".join(layer_documents(path, template, once, root, True))
        write(path, unity.HEADER + text)


def look_fields(spec):
    fields = {"_" + field: stamp_ref(spec[field]) if spec.get(field) else unity.reference() for field in EFFECT_FIELDS}
    marking = spec.get("marking")
    fields["_warning"] = new_material_ref("Danger_" + marking) if marking else unity.reference()
    has_fill = marking and not marking.endswith("Ring")
    fill = "Danger_Fill_Disc" if marking and marking.endswith("Disc") else "Danger_Fill_Strip"
    fields["_fill"] = new_material_ref(fill) if has_fill else unity.reference()
    fields.update({"_" + field: float(spec.get(field, usual)) for field, usual in NUMBER_FIELDS.items()})
    fields["_windUpSound"] = sound_index(spec.get("windUpSound", "None"))
    fields["_strikeSound"] = sound_index(spec["strikeSound"])
    fields["_leavesCloud"] = int(spec.get("leavesCloud", False))
    return fields


def look_path(name):
    return f"{LOOKS}{name}.asset"


def look_ref(name):
    return unity.asset_ref(unity.guid_for(look_path(name)), 11400000, 2)


def build_looks():
    folder_meta(LOOKS)
    script = read_guid(SCRIPTS + "Strike/StrikeLook.cs")
    for name, spec in {**looks.ALIEN_LOOKS, **looks.BOSS_LOOKS}.items():
        body = unity.behaviour(script, KEYWORDS + "StrikeLook", look_fields(spec), name=name)
        write(look_path(name), unity.HEADER + unity.document(114, 11400000, "MonoBehaviour", body))
        native_meta(look_path(name), 11400000)


def link_sounds():
    """The wav files come from Tools/make_strike_sfx.py; the bank follows the order of the SoundId enum."""
    clip_meta = read(SFX + "boss_spit.wav.meta")
    data, bank = read(SOUNDS + "Sound_BossSpit.asset"), read(SOUNDS + "SoundBank.asset")
    for sound, (_, volume) in STRIKE_SOUNDS.items():
        clip, path = f"{SFX}{file_name(sound)}.wav", f"{SOUNDS}Sound_{sound}.asset"
        write(clip + ".meta", re.sub(r"^guid: \w+", "guid: " + unity.guid_for(clip), clip_meta, flags=re.M))
        text = data.replace("m_Name: Sound_BossSpit", f"m_Name: Sound_{sound}")
        text = re.sub(r"(fileID: 8300000, guid: )\w+", rf"\g<1>{unity.guid_for(clip)}", text)
        write(path, re.sub(r"_volume: .*", f"_volume: {volume}", text))
        native_meta(path, 11400000)
        entry = f"  - {unity.flow(unity.asset_ref(unity.guid_for(path), 11400000, 2))}\n"
        bank = bank if entry in bank else bank.rstrip("\n") + "\n" + entry
    write(SOUNDS + "SoundBank.asset", bank)
    keep_out_of_lfs(SFX, [file_name(sound) + ".wav" for sound in STRIKE_SOUNDS])


def link_aliens():
    path = "Assets/Data/Enemies/XenoCrawler.asset"
    text = re.sub(r"    _strikes:.*\n(?:    - .*\n)*", "", read(path))
    rows = "".join(f"    - {unity.flow(look_ref(name))}\n" for name in looks.ALIEN_ORDER)
    write(path, text.replace("  _aliens:\n", "  _aliens:\n    _strikes:\n" + rows))


def link_bosses():
    for path, names in looks.BOSS_MOVES.items():
        text = re.sub(r"      _look: .*\n|    _warning: .*\n|    _projectile: .*\n", "", read(path))
        order = iter(names)
        text = re.sub(r"      _summonKind: .*\n", lambda found: found.group(0) + f"      _look: {unity.flow(look_ref(next(order)))}\n",
                      text)
        if next(order, None):
            raise ValueError(f"{path} has fewer moves than looks")
        glob = looks.PROJECTILES.get(path)
        write(path, text if glob is None else link_glob(text, f"{GLOBS}{glob}.prefab"))
    text = re.sub(r"  _looks:.*\n(?:  - .*\n)*", "", read(looks.TITAN_ASSET))
    rows = "".join(f"  - {unity.flow(look_ref(name))}\n" for name in looks.TITAN_LOOKS)
    write(looks.TITAN_ASSET, text.rstrip("\n") + "\n  _looks:\n" + rows)


def link_glob(text, path):
    link = unity.flow(unity.asset_ref(unity.guid_for(path), unity.file_id(path, "script"), 3))
    return re.sub(r"  _spit:\n", f"  _spit:\n    _projectile: {link}\n", text)


def main():
    template = unity.template(ROOT / "Assets/VFX/Prefabs/VFX_JetEmbers.prefab")
    build_textures()
    build_materials()
    build_meshes()
    build_effects(template)
    build_globs(template)
    build_clouds(template)
    build_looks()
    link_sounds()
    link_aliens()
    link_bosses()


if __name__ == "__main__":
    main()

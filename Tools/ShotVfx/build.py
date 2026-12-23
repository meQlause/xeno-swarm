"""Builds the elemental shot effects: textures, materials, prefabs and ShotLook assets, then links each heavy weapon.
Usage: python Tools/ShotVfx/build.py [project_dir]. Rerunning overwrites these assets, also after edits in Unity."""
import pathlib
import re
import sys

import effects
import particles
import textures
import unity_yaml as unity

ROOT = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else pathlib.Path(__file__).resolve().parents[2])
TEXTURES, MATERIALS = "Assets/VFX/Textures/", "Assets/VFX/Materials/"
PREFABS, BODIES = "Assets/VFX/Prefabs/Shots/", "Assets/Prefabs/Weapons/Bodies/"
LOOKS, HEAVY = "Assets/Data/Weapons/Looks/", "Assets/Data/Weapons/Heavy/"
MODEL_ROOT, MODEL_TRANSFORM = 919132149155446097, -8679921383154817045
SHEET, ARC = "VFX_ShotElements", "VFX_LightningArc"

MATERIAL_SPECS = {
    "sheet_add": ("Shot_Elements_Add", "Add_Ring_White", SHEET, 2.4),
    "sheet_alpha": ("Shot_Elements_Alpha", "Alpha_Smoke_White", SHEET, 1),
    "beam": ("Shot_Beam", "Add_Ring_White", "VFX_ShotBeam", 3),
    "arc": ("Shot_Arc", "Add_Ring_White", "VFX_ShotArc", 3),
}
EXISTING_MATERIALS = {"spark": "Add_Spark_White", "ring": "Add_Ring_White"}
BODY_MODELS = {
    "Body_SawBlade": ("SawLauncher/SawBlade", 2.1),
    "Body_Mine": ("MineLayer/Mine", 2.2),
    "Body_BlackHole": ("BlackHole/BlackHoleGrenade", 2.2),
    "Body_Drone": ("Drone/CompanionDrone", 1.5),
}
LOOK_SPECS = {
    "Look_Tracer": {"muzzle": "VFX_Muzzle_Kinetic", "impact": "VFX_Hit_Kinetic", "trail": "beam"},
    "Look_Shotgun": {"muzzle": "VFX_Muzzle_Shotgun", "impact": "VFX_Hit_Kinetic", "ignitedImpact": "VFX_Hit_Fire",
                     "trail": "beam"},
    "Look_Fire": {"muzzle": "VFX_Muzzle_Fire", "impact": "VFX_Hit_Fire", "stream": "VFX_Stream_Fire"},
    "Look_Frost": {"muzzle": "VFX_Muzzle_Frost", "impact": "VFX_Hit_Frost", "stream": "VFX_Stream_Frost"},
    "Look_Shock": {"muzzle": "VFX_Muzzle_Shock", "impact": "VFX_Hit_Shock", "arc": ARC},
    "Look_Rail": {"muzzle": "VFX_Muzzle_Shock", "impact": "VFX_Hit_Shock", "arc": ARC, "trail": "arc"},
    "Look_Plasma": {"blast": "VFX_Blast_Plasma"},
    "Look_Void": {"muzzle": "VFX_Muzzle_Void", "blast": "VFX_Blast_Void", "body": "Body_BlackHole"},
    "Look_Saw": {"muzzle": "VFX_Muzzle_Kinetic", "impact": "VFX_Hit_Kinetic", "body": "Body_SawBlade"},
    "Look_Mine": {"muzzle": "VFX_Muzzle_Kinetic", "body": "Body_Mine"},
    "Look_Drone": {"impact": "VFX_Hit_Volt", "trail": "beam", "body": "Body_Drone"},
}
WEAPON_LOOKS = {
    "rifle": "Look_Tracer", "minigun": "Look_Tracer", "shotgun": "Look_Shotgun", "flamer": "Look_Fire",
    "cryo": "Look_Frost", "arcgun": "Look_Shock", "railgun": "Look_Rail", "launcher": "Look_Plasma",
    "blackhole": "Look_Void", "sawlauncher": "Look_Saw", "minelayer": "Look_Mine", "drone": "Look_Drone",
}
LOOK_FIELDS = ("muzzle", "impact", "ignitedImpact", "blast", "stream", "arc", "trail", "body")
STRANDS = ((0.5, (0.45, 0.22, 1, 0.4)), (0.2, (0.95, 0.9, 1, 1)), (0.11, (0.72, 0.52, 1, 0.9)))
BLANK_META_TAIL = "  userData: \n  assetBundleName: \n  assetBundleVariant: \n"


def write(path, text):
    target = ROOT / path
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(text, newline="\n")


def read_guid(path):
    return re.search(r"^guid: (\w+)", (ROOT / (path + ".meta")).read_text(), re.M).group(1)


def write_meta(path, importer):
    head = f"fileFormatVersion: 2\nguid: {unity.guid_for(path)}\n"
    write(path + ".meta", head + importer + BLANK_META_TAIL)


def folder_meta(path):
    write_meta(path.rstrip("/"), "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n")


def prefab_meta(path):
    write_meta(path, "PrefabImporter:\n  externalObjects: {}\n")


def native_meta(path, main):
    write_meta(path, f"NativeFormatImporter:\n  externalObjects: {{}}\n  mainObjectFileID: {main}\n")


def build_textures():
    textures.build(ROOT / TEXTURES)
    source = (ROOT / (TEXTURES + "VFX_Glow.png.meta")).read_text()
    for name in (SHEET, "VFX_ShotBeam", "VFX_ShotArc"):
        path = f"{TEXTURES}{name}.png"
        write(path + ".meta", re.sub(r"^guid: \w+", "guid: " + unity.guid_for(path), source, flags=re.M))


def build_materials():
    for name, base, texture, boost in MATERIAL_SPECS.values():
        text = (ROOT / f"{MATERIALS}{base}.mat").read_text()
        text = text.replace(f"m_Name: {base}", f"m_Name: {name}")
        texture_guid = unity.guid_for(f"{TEXTURES}{texture}.png")
        text = re.sub(r"(_BaseMap:\n\s+m_Texture: \{fileID: 2800000, guid: )\w+", r"\g<1>" + texture_guid, text)
        color = f"{{r: {boost}, g: {boost}, b: {boost}, a: 1}}"
        text = re.sub(r"(- _(?:Base)?Color: )\{.*\}", r"\g<1>" + color, text)
        write(f"{MATERIALS}{name}.mat", text)
        native_meta(f"{MATERIALS}{name}.mat", 2100000)


def material_ref(key):
    if key in EXISTING_MATERIALS:
        guid = read_guid(f"{MATERIALS}{EXISTING_MATERIALS[key]}.mat")
    else:
        guid = unity.guid_for(f"{MATERIALS}{MATERIAL_SPECS[key][0]}.mat")
    return unity.asset_ref(guid, 2100000, 2)


def layer_documents(path, template, layer, links):
    ids = {part: unity.file_id(path, layer["name"] + part) for part in ("go", "tr", "ps", "psr")}
    father, children, title = links
    system = particles.build_system(template[198], ids["go"], layer)
    renderer = particles.build_renderer(template[199], ids["go"], layer, material_ref(layer["material"]))
    body = unity.transform(ids["go"], father, children, (0, layer.get("lift", 0), 0))
    return (unity.document(1, ids["go"], "GameObject", unity.game_object(title, [ids["tr"], ids["ps"], ids["psr"]]))
            + unity.document(4, ids["tr"], "Transform", body)
            + unity.document(198, ids["ps"], "ParticleSystem", system)
            + unity.document(199, ids["psr"], "ParticleSystemRenderer", renderer))


def build_effects(template):
    folder_meta(PREFABS)
    for group in (effects.STREAMS, effects.MUZZLES, effects.HITS, effects.BLASTS):
        for name, layers in group.items():
            path = f"{PREFABS}{name}.prefab"
            if group is effects.STREAMS:
                layers = [{**layer, "loops": True, "awake": False, "length": 1} for layer in layers]
            root = unity.file_id(path, layers[0]["name"] + "tr")
            children = [unity.file_id(path, layer["name"] + "tr") for layer in layers[1:]]
            text = layer_documents(path, template, layers[0], (0, children, name))
            for layer in layers[1:]:
                text += layer_documents(path, template, layer, (root, [], layer["name"]))
            write(path, unity.HEADER + text)
            prefab_meta(path)


def model_instance(anchor, parent, model_guid, scale):
    def change(target, field, value):
        return {"target": unity.asset_ref(model_guid, target, 3), "propertyPath": field, "value": value,
                "objectReference": unity.reference()}

    changes = [change(MODEL_TRANSFORM, f"m_LocalScale.{axis}", scale) for axis in "xyz"]
    changes += [change(MODEL_TRANSFORM, f"m_LocalPosition.{axis}", 0) for axis in "xyz"]
    changes += [change(MODEL_TRANSFORM, f"m_LocalRotation.{axis}", int(axis == "w")) for axis in "wxyz"]
    changes += [change(MODEL_TRANSFORM, f"m_LocalEulerAnglesHint.{axis}", 0) for axis in "xyz"]
    changes.append(change(MODEL_ROOT, "m_Name", "Model"))
    modification = {
        "serializedVersion": 3, "m_TransformParent": {"fileID": parent}, "m_Modifications": changes,
        "m_RemovedComponents": [], "m_RemovedGameObjects": [], "m_AddedGameObjects": [], "m_AddedComponents": [],
    }
    return unity.document(1001, anchor, "PrefabInstance", {
        "m_ObjectHideFlags": 0, "serializedVersion": 2, "m_Modification": modification,
        "m_SourcePrefab": unity.asset_ref(model_guid, 100100000, 3)})


def build_bodies(template):
    folder_meta(BODIES)
    for name, layers in effects.BODIES.items():
        path = f"{BODIES}{name}.prefab"
        model, scale = BODY_MODELS[name]
        guid = read_guid(f"Assets/Models/Weapons_v2/{model}.fbx")
        owner, root, instance, mesh = (unity.file_id(path, part) for part in ("go", "tr", "model", "modeltr"))
        children = [mesh] + [unity.file_id(path, layer["name"] + "tr") for layer in layers]
        text = unity.document(1, owner, "GameObject", unity.game_object(name, [root]))
        text += unity.document(4, root, "Transform", unity.transform(owner, 0, children))
        text += model_instance(instance, root, guid, scale)
        text += (f"--- !u!4 &{mesh} stripped\nTransform:\n  m_CorrespondingSourceObject: "
                 f"{{fileID: {MODEL_TRANSFORM}, guid: {guid}, type: 3}}\n"
                 f"  m_PrefabInstance: {{fileID: {instance}}}\n  m_PrefabAsset: {{fileID: 0}}\n")
        for layer in layers:
            text += layer_documents(path, template, layer, (root, [], layer["name"]))
        write(path, unity.HEADER + text)
        prefab_meta(path)


def build_arc():
    path = f"{PREFABS}{ARC}.prefab"
    owner, root, script = (unity.file_id(path, part) for part in ("go", "tr", "script"))
    strands = [{"_width": width, "_color": particles.rgba(color)} for width, color in STRANDS]
    fields = {"_material": material_ref("beam"), "_strands": strands, "_pointCount": 11, "_lifeSeconds": 0.24,
              "_jitterSeconds": 0.045, "_sway": 0.1}
    body = unity.behaviour(read_guid("Assets/Scripts/Weapons/LightningArc.cs"),
                           "ALS.Weapons::ALS.Weapons.LightningArc", fields, owner)
    write(path, unity.HEADER
          + unity.document(1, owner, "GameObject", unity.game_object(ARC, [root, script]))
          + unity.document(4, root, "Transform", unity.transform(owner, 0, []))
          + unity.document(114, script, "MonoBehaviour", body))
    prefab_meta(path)


def look_reference(field, value):
    if value is None:
        return unity.reference()
    if field == "trail":
        return material_ref(value)
    path = f"{BODIES if field == 'body' else PREFABS}{value}.prefab"
    if field == "body":
        anchor = unity.file_id(path, "go")
    elif field == "arc":
        anchor = unity.file_id(path, "script")
    else:
        anchor = unity.file_id(path, layers_of(value)[0]["name"] + "ps")
    return unity.asset_ref(unity.guid_for(path), anchor, 3)


def layers_of(name):
    for group in (effects.STREAMS, effects.MUZZLES, effects.HITS, effects.BLASTS):
        if name in group:
            return group[name]
    raise KeyError(name)


def build_looks():
    folder_meta(LOOKS)
    script = read_guid("Assets/Scripts/Weapons/ShotLook.cs")
    for name, spec in LOOK_SPECS.items():
        path = f"{LOOKS}{name}.asset"
        fields = {"_" + field: look_reference(field, spec.get(field)) for field in LOOK_FIELDS}
        body = unity.behaviour(script, "ALS.Weapons::ALS.Weapons.ShotLook", fields, name=name)
        write(path, unity.HEADER + unity.document(114, 11400000, "MonoBehaviour", body))
        native_meta(path, 11400000)


def link_weapons():
    for weapon, look in WEAPON_LOOKS.items():
        path = f"{HEAVY}{weapon}.asset"
        guid = unity.guid_for(f"{LOOKS}{look}.asset")
        text = re.sub(r"  _look: .*\n", "", (ROOT / path).read_text())
        link = f"  _look: {{fileID: 11400000, guid: {guid}, type: 2}}\n"
        write(path, re.sub(r"(  _bolt: .*\n)", r"\g<1>" + link, text))


def main():
    template = unity.template(ROOT / "Assets/VFX/Prefabs/VFX_JetEmbers.prefab")
    build_textures()
    build_materials()
    build_effects(template)
    build_bodies(template)
    build_arc()
    build_looks()
    link_weapons()


if __name__ == "__main__":
    main()

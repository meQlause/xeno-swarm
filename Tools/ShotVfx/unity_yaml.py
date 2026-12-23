"""Reads one particle system from an existing prefab as a template and writes Unity YAML in the editor's own layout."""
import hashlib
import re

import yaml

HEADER = "%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n"
FLOW_KEYS = ({"x", "y"}, {"x", "y", "z"}, {"x", "y", "z", "w"}, {"r", "g", "b", "a"})


def guid_for(path):
    return hashlib.md5(("xeno-shot-vfx:" + path).encode()).hexdigest()


def file_id(path, name):
    digest = hashlib.sha256((path + "#" + name).encode()).digest()
    return int.from_bytes(digest[:8], "big") % (2 ** 62) + 2 ** 61


def scalar(value):
    if value is None:
        return ""
    if isinstance(value, bool):
        return str(int(value))
    if isinstance(value, float):
        if value == int(value) and abs(value) < 1e15:
            return str(int(value))
        return f"{value:.8g}"
    return str(value)


def is_flow(value):
    return isinstance(value, dict) and (set(value) in FLOW_KEYS or "fileID" in value)


def flow(value):
    return "{" + ", ".join(f"{key}: {scalar(item)}" for key, item in value.items()) + "}"


def emit(value, indent=0):
    pad = " " * indent
    lines = []
    for key, item in value.items():
        if is_flow(item):
            lines.append(f"{pad}{key}: {flow(item)}")
        elif isinstance(item, dict):
            lines.append(f"{pad}{key}:")
            lines.extend(emit(item, indent + 2))
        elif isinstance(item, list):
            lines.extend(emit_list(key, item, indent))
        else:
            lines.append(f"{pad}{key}: {scalar(item)}")
    return lines


def emit_list(key, items, indent):
    pad = " " * indent
    if not items:
        return [f"{pad}{key}: []"]
    lines = [f"{pad}{key}:"]
    for item in items:
        if is_flow(item):
            lines.append(f"{pad}- {flow(item)}")
        elif isinstance(item, dict):
            body = emit(item, indent + 2)
            lines.append(f"{pad}- {body[0].lstrip()}")
            lines.extend(body[1:])
        else:
            lines.append(f"{pad}- {scalar(item)}")
    return lines


def document(class_id, anchor, kind, body):
    return f"--- !u!{class_id} &{anchor}\n{kind}:\n" + "\n".join(emit(body, 2)) + "\n"


class NoDates(yaml.SafeLoader):
    pass


NoDates.yaml_implicit_resolvers = {
    first: [(tag, regexp) for tag, regexp in resolvers if tag in ("tag:yaml.org,2002:int", "tag:yaml.org,2002:null")]
    for first, resolvers in yaml.SafeLoader.yaml_implicit_resolvers.items()
}


def template(prefab):
    parts = {}
    for chunk in prefab.read_text().split("--- !u!")[1:]:
        class_id, _, rest = chunk.partition(" ")
        kind = re.search(r"^(\w+):$", rest, re.M).group(1)
        parts[int(class_id)] = (rest.split("\n", 1)[1], kind)
    return {class_id: yaml.load(text, NoDates)[kind] for class_id, (text, kind) in parts.items()}


def reference():
    return {"fileID": 0}


def asset_ref(guid, anchor, kind):
    return {"fileID": anchor, "guid": guid, "type": kind}


PREFAB_LINKS = ("m_CorrespondingSourceObject", "m_PrefabInstance", "m_PrefabAsset")


def object_head():
    return {"m_ObjectHideFlags": 0, **{link: reference() for link in PREFAB_LINKS}}


def game_object(name, components):
    return {
        **object_head(),
        "serializedVersion": 6,
        "m_Component": [{"component": {"fileID": anchor}} for anchor in components],
        "m_Layer": 0,
        "m_Name": name,
        "m_TagString": "Untagged",
        "m_Icon": reference(),
        "m_NavMeshLayer": 0,
        "m_StaticEditorFlags": 0,
        "m_IsActive": 1,
    }


def transform(owner, father, children, position=(0, 0, 0)):
    return {
        **object_head(),
        "m_GameObject": {"fileID": owner},
        "serializedVersion": 2,
        "m_LocalRotation": {"x": 0, "y": 0, "z": 0, "w": 1},
        "m_LocalPosition": dict(zip("xyz", position)),
        "m_LocalScale": {"x": 1, "y": 1, "z": 1},
        "m_ConstrainProportionsScale": 0,
        "m_Children": [{"fileID": child} for child in children],
        "m_Father": {"fileID": father},
        "m_LocalEulerAnglesHint": {"x": 0, "y": 0, "z": 0},
    }


def behaviour(script_guid, identifier, fields, owner=0, name=""):
    return {
        **object_head(),
        "m_GameObject": {"fileID": owner},
        "m_Enabled": 1,
        "m_EditorHideFlags": 0,
        "m_Script": asset_ref(script_guid, 11500000, 3),
        "m_Name": name,
        "m_EditorClassIdentifier": identifier,
        **fields,
    }

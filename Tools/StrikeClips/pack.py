"""Adds import settings for the exported clip files and controllers that play them. Needs PyYAML and xxhash.
Usage: python Tools/StrikeClips/pack.py <output_dir> [project_dir], after export_clips.py wrote to the same output."""
import pathlib
import re
import sys

import xxhash

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[1] / "ShotVfx"))
import unity_yaml as unity  # noqa: E402

OUT = pathlib.Path(sys.argv[1])
ROOT = pathlib.Path(sys.argv[2] if len(sys.argv) > 2 else pathlib.Path(__file__).resolve().parents[2])
FRAMES = {"SpineVolley": 45, "BroodCall": 51, "SandPulse": 42, "PoreSpit": 42, "Heartbeat": 36, "Lunge": 24}
STATES = {
    "HiveWarden": {"Spit": "SpineVolley", "Spawn": "BroodCall"},
    "DuneLeviathan": {"Pulse": "SandPulse"},
    "HeartOfTheHive": {"Spit": "PoreSpit", "Pulse": "Heartbeat"},
    "Mimic": {"Lunge": "Lunge"},
}


def clip_id(clip):
    value = xxhash.xxh64_intdigest(f"Type:AnimationClip->Armature|{clip}0".encode())
    return value - (1 << 64) if value >= 1 << 63 else value


def clip_file(model):
    return f"Assets/Models/{model}/{model}_Attacks.fbx"


def write(path, text):
    target = OUT / path
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(text, newline="\n")


def clip_entry(sample, clip):
    text = re.sub(r"name: \w+", f"name: {clip}", sample, count=1)
    text = re.sub(r"takeName: .*", f"takeName: Armature|{clip}", text)
    text = re.sub(r"internalID: .*", f"internalID: {clip_id(clip)}", text)
    text = re.sub(r"firstFrame: .*", "firstFrame: 0", text)
    text = re.sub(r"lastFrame: .*", f"lastFrame: {FRAMES[clip]}", text)
    return re.sub(r"(loop|loopTime|loopBlend): 1", r"\g<1>: 0", text)


def import_settings(model):
    source = (ROOT / f"Assets/Models/{model}/{model}.fbx.meta").read_text()
    head, clips, tail = re.fullmatch(r"(.*?    clipAnimations:\n)(.*?)(    isReadable: .*)", source, re.S).groups()
    sample = re.match(r"    - serializedVersion.*?(?=    - serializedVersion|\Z)", clips, re.S).group(0)
    sample = re.sub(r"      events:\n(?:      - .*\n(?:        .*\n)*)+", "      events: []\n", sample)
    head = re.sub(r"^guid: \w+", f"guid: {unity.guid_for(clip_file(model))}", head, flags=re.M)
    head = re.sub(r"  externalObjects:\n.*?(?=  materials:\n)", "  externalObjects: {}\n", head, flags=re.S)
    head = re.sub(r"materialImportMode: \d", "materialImportMode: 0", head)
    entries = "".join(clip_entry(sample, clip) for clip in STATES[model].values())
    write(clip_file(model) + ".meta", head + entries + tail)


def motion(model, clip):
    return f"m_Motion: {{fileID: {clip_id(clip)}, guid: {unity.guid_for(clip_file(model))}, type: 3}}"


def with_new_state(parts, state, path):
    """Copies the Attack state and its way back to walking under a new name, and lists it in the state machine."""
    sample = next(part for part in parts if part.startswith("--- !u!1102") and "m_Name: Attack\n" in part)
    anchor = unity.file_id(path, state)
    added = re.sub(r"^--- !u!1102 &-?\d+", f"--- !u!1102 &{anchor}", sample).replace("m_Name: Attack\n", f"m_Name: {state}\n")
    back = re.search(r"  m_Transitions:\n  - \{fileID: (-?\d+)\}\n", sample).group(1)
    way_back = unity.file_id(path, state + "Exit")
    added = added.replace(f"{{fileID: {back}}}", f"{{fileID: {way_back}}}")
    added += next(part for part in parts if part.startswith(f"--- !u!1101 &{back}\n")).replace(back, str(way_back), 1)
    entry = f"  - serializedVersion: 1\n    m_State: {{fileID: {anchor}}}\n    m_Position: {{x: 410, y: 390, z: 0}}\n"
    listed = [part.replace("  m_ChildStateMachines:", entry + "  m_ChildStateMachines:") if part.startswith("--- !u!1107") else part
              for part in parts]
    return listed + [added]


def controller(model):
    path = f"Assets/Animation/Art/{model}.controller"
    parts = re.split(r"(?=^--- !u!)", (ROOT / path).read_text(), flags=re.M)
    for state, clip in STATES[model].items():
        if not any(f"m_Name: {state}\n" in part for part in parts):
            parts = with_new_state(parts, state, path)
        parts = [re.sub(r"m_Motion: .*", motion(model, clip), part)
                 if part.startswith("--- !u!1102") and f"m_Name: {state}\n" in part else part for part in parts]
    write(path, "".join(parts))


if __name__ == "__main__":
    for name in STATES:
        import_settings(name)
        controller(name)

"""Writes <Model>_Attacks.fbx with only the armature and the new attack clips. Needs Blender's bpy.
Usage: python Tools/StrikeClips/export_clips.py [project_dir] [output_dir]"""
import pathlib
import sys

import bpy

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import strike_clips  # noqa: E402

ROOT = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else pathlib.Path(__file__).resolve().parents[2])
OUT = pathlib.Path(sys.argv[2]) if len(sys.argv) > 2 else ROOT


def export(model):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(ROOT / f"Assets/Models/{model}/{model}.fbx"))
    arm = next(entry for entry in bpy.data.objects if entry.type == "ARMATURE")
    names = {f"Armature|{clip}" for clip in strike_clips.add_clips(bpy, arm, model)}
    for entry in [entry for entry in bpy.data.objects if entry is not arm]:
        bpy.data.objects.remove(entry)
    for action in [action for action in bpy.data.actions if action.name not in names]:
        bpy.data.actions.remove(action)
    for action in bpy.data.actions:
        action.name = action.name.split("|")[-1]
    anchor = bpy.data.objects.new("ClipAnchor", None)
    bpy.context.scene.collection.objects.link(anchor)
    target = OUT / f"Assets/Models/{model}/{model}_Attacks.fbx"
    target.parent.mkdir(parents=True, exist_ok=True)
    bpy.context.scene.render.fps = strike_clips.FPS
    bpy.ops.export_scene.fbx(
        filepath=str(target), object_types={"ARMATURE", "EMPTY"}, axis_forward="-Z", axis_up="Y", apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False, add_leaf_bones=False, bake_anim=True,
        bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True,
        bake_anim_simplify_factor=0.0)


if __name__ == "__main__":
    for name in strike_clips.CLIPS:
        export(name)

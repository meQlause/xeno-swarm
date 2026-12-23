"""Attack clips that the first rigs did not have, keyed as offsets from a rest clip. Angles in degrees around the
rig's axes: x leans forward, y rolls, z turns."""
import math

import mathutils

FPS = 30


def smooth(share):
    return share * share * (3 - 2 * share)


def value_at(keys, time):
    """Keys are (seconds, value) or (seconds, value, "hit"): a hit accelerates into its key instead of easing."""
    if time <= keys[0][0]:
        return keys[0][1]
    for before, after in zip(keys, keys[1:]):
        if time <= after[0]:
            share = (time - before[0]) / (after[0] - before[0])
            share = share ** 2.4 if len(after) > 2 else smooth(share)
            return before[1] + (after[1] - before[1]) * share
    return keys[-1][1]


def mirrored(tracks):
    """Copies every left bone to the right side with roll and turn reversed."""
    result = dict(tracks)
    for (bone, channel), keys in tracks.items():
        if bone.endswith("_L") or "_L_" in bone:
            sign = -1 if channel in ("ry", "rz", "px") else 1
            twin = bone.replace("_L_", "_R_") if "_L_" in bone else bone[:-2] + "_R"
            result[(twin, channel)] = [(key[0], key[1] * sign, *key[2:]) for key in keys]
    return result


def shake(start, stop, size, rate, base=0.0):
    steps = int((stop - start) * rate * 2)
    return [(start + (stop - start) * step / steps, base + size * (1 if step % 2 else -1)) for step in range(1, steps)]


def spine_volley():
    curl = [(0, 0), (0.45, 26), *shake(0.45, 0.68, 1.6, 14, 28), (0.68, 30), (0.8, -24, "hit"), (0.95, -17), (1.5, 0)]
    return mirrored({
        ("Torso", "rx"): curl,
        ("Hips", "pz"): [(0, 0), (0.45, -0.42), (0.68, -0.48), (0.8, 0.22, "hit"), (1.0, 0.05), (1.5, 0)],
        ("Hips", "rx"): [(0, 0), (0.5, 10), (0.8, -8, "hit"), (1.5, 0)],
        ("Head", "rx"): [(0, 0), (0.5, 24), (0.8, -34, "hit"), (1.05, -20), (1.5, 0)],
        ("Jaw", "rx"): [(0, 0), (0.6, 0), (0.8, 30, "hit"), (1.1, 22), (1.45, 0)],
        ("Crest", "rx"): [(0, 0), (0.6, 14), (0.8, -30, "hit"), (1.5, 0)],
        ("ArmUp_L", "rx"): [(0, 0), (0.5, -46), (0.68, -52), (0.82, 28, "hit"), (1.05, 18), (1.5, 0)],
        ("ArmUp_L", "ry"): [(0, 0), (0.5, 30), (0.68, 34), (0.82, -72, "hit"), (1.05, -58), (1.5, 0)],
        ("ArmLow_L", "rx"): [(0, 0), (0.5, -58), (0.68, -64), (0.84, 12, "hit"), (1.5, 0)],
        ("ChestArmor_L", "rz"): [(0, 0), (0.68, -6), (0.8, 24, "hit"), (1.1, 18), (1.5, 0)],
        ("Thigh_L", "rx"): [(0, 0), (0.5, -20), (0.8, 6, "hit"), (1.5, 0)],
        ("Shin_L", "rx"): [(0, 0), (0.5, 34), (0.8, -6, "hit"), (1.5, 0)],
        ("Foot_L", "rx"): [(0, 0), (0.5, -24), (0.8, 8, "hit"), (1.5, 0)],
    }), 1.5


def brood_call():
    def pulse(low, high):
        return [(0, 0), (0.4, low), (0.7, high), (0.8, high * 0.8), (0.9, high * 1.15, "hit"), (1.05, high * 0.85),
                (1.2, high * 1.05), (1.7, 0)]
    return mirrored({
        ("Torso", "rx"): pulse(12, -20),
        ("Hips", "pz"): [(0, 0), (0.4, -0.15), (0.75, 0.12), (0.9, -0.2, "hit"), (1.1, 0.05), (1.7, 0)],
        ("Head", "rx"): pulse(16, -40),
        ("Head", "rz"): [(0, 0), (0.7, 0), *shake(0.9, 1.3, 5, 9), (1.4, 0)],
        ("Jaw", "rx"): [(0, 0), (0.6, 8), (0.9, 38, "hit"), (1.3, 32), (1.6, 0)],
        ("Crest", "rx"): pulse(6, -22),
        ("ArmUp_L", "ry"): [(0, 0), (0.4, -6), (0.85, -108), (0.95, -118, "hit"), (1.25, -106), (1.7, 0)],
        ("ArmUp_L", "rx"): [(0, 0), (0.4, -12), (0.85, -26), (1.25, -22), (1.7, 0)],
        ("ArmLow_L", "ry"): [(0, 0), (0.85, -34), (1.25, -44), (1.7, 0)],
        ("ChestArmor_L", "rz"): [(0, 0), (0.9, 14, "hit"), (1.25, 10), (1.7, 0)],
        ("Thigh_L", "rx"): [(0, 0), (0.4, -12), (0.75, 4), (0.9, -10, "hit"), (1.7, 0)],
        ("Shin_L", "rx"): [(0, 0), (0.4, 20), (0.75, -4), (0.9, 16, "hit"), (1.7, 0)],
        ("Foot_L", "rx"): [(0, 0), (0.4, -9), (0.75, 0), (0.9, -7, "hit"), (1.7, 0)],
    }), 1.7


def sand_pulse():
    tracks = {}
    for index, bend in enumerate((-3, -5, -8, -10, -11, -9, -5, 0)):
        late = 0.016 * (7 - index)
        bone = f"Seg{8 - index:02d}"
        tracks[(bone, "rx")] = [(0, 0), (0.34 + late, bend), (0.44 + late, bend * 1.08), (0.6 + late * 0.5, 4.3, "hit"),
                                (0.8 + late, 2), (1.4, 0)]
    tracks[("Head", "rx")] = [(0, 0), (0.36, 24), (0.46, 30), (0.6, -20, "hit"), (0.85, -8), (1.4, 0)]
    for petal, axis, sign in (("Petal1", "rx", -1), ("Petal3", "rx", 1), ("Petal2", "rz", 1), ("Petal4", "rz", -1)):
        tracks[(petal, axis)] = [(0, 0), (0.44, 8 * sign), (0.6, 0), (0.7, 26 * sign), (1.0, 16 * sign), (1.4, 0)]
    return tracks, 1.4


def around(count, step, offset):
    return [(index + 1, math.radians(offset + step * index)) for index in range(count)]


def pore_spit():
    tracks = {
        ("Heart", "s"): [(0, 1), (0.42, 0.86), (0.52, 0.84), (0.6, 1.13, "hit"), (0.8, 0.98), (1.0, 1.03), (1.4, 1)],
        ("Heart", "pz"): [(0, 0), (0.5, -0.3), (0.62, 0.35, "hit"), (1.0, 0.05), (1.4, 0)],
        ("Core", "s"): [(0, 1), (0.5, 0.8), (0.62, 1.35, "hit"), (1.4, 1)],
    }
    for pore in range(1, 5):
        tracks[(f"Pore{pore}", "s")] = [(0, 1), (0.5, 0.6), (0.6, 1.6, "hit"), (0.95, 1.2), (1.4, 1)]
    for rib, angle in around(6, 60, 0):
        inward = [(0, 0), (0.5, 9), (0.62, -14, "hit"), (0.9, -8), (1.4, 0)]
        tracks[(f"Rib{rib}", "rx")] = [(key[0], key[1] * math.sin(angle), *key[2:]) for key in inward]
        tracks[(f"Rib{rib}", "ry")] = [(key[0], -key[1] * math.cos(angle), *key[2:]) for key in inward]
    return tracks, 1.4


def heartbeat():
    beat = [(0, 1), (0.14, 0.92), (0.24, 1.09, "hit"), (0.32, 0.94), (0.4, 1.2, "hit"), (0.58, 0.97), (0.8, 1.02), (1.2, 1)]
    tracks = {
        ("Heart", "s"): beat,
        ("Core", "s"): [(key[0], 1 + (key[1] - 1) * 2.2, *key[2:]) for key in beat],
        ("Heart", "pz"): [(0, 0), (0.3, 0.12), (0.4, -0.2, "hit"), (0.7, 0.05), (1.2, 0)],
    }
    for rib, angle in around(6, 60, 0):
        open_up = [(0, 0), (0.24, -5, "hit"), (0.32, 2), (0.42, -15, "hit"), (0.75, -4), (1.2, 0)]
        tracks[(f"Rib{rib}", "rx")] = [(key[0], key[1] * math.sin(angle), *key[2:]) for key in open_up]
        tracks[(f"Rib{rib}", "ry")] = [(key[0], -key[1] * math.cos(angle), *key[2:]) for key in open_up]
    for root, angle in around(6, 60, -50):
        lift = [(0, 0), (0.28, -13), (0.4, 4, "hit"), (0.6, -2), (1.2, 0)]
        tracks[(f"R{root}_2", "rx")] = [(key[0], -key[1] * math.sin(angle), *key[2:]) for key in lift]
        tracks[(f"R{root}_2", "ry")] = [(key[0], key[1] * math.cos(angle), *key[2:]) for key in lift]
    return tracks, 1.2


def mimic_lunge():
    """A flat leap: the arms reach ahead, the legs trail, and the body stays stretched until the bite."""
    def reach(peak, hold):
        return [(0, 0), (0.12, peak, "hit"), (0.62, hold), (0.8, 0)]
    return mirrored({
        ("hips", "rx"): reach(38, 44),
        ("root", "pz"): [(0, 0), (0.14, 0.12), (0.4, 0.2), (0.66, 0.02), (0.8, 0)],
        ("spine", "rx"): reach(16, 20),
        ("al_head", "rx"): reach(-46, -52),
        ("al_jaw_L", "rz"): [(0, 0), (0.14, 34), (0.6, 44), (0.68, -6, "hit"), (0.8, 0)],
        ("al_arm_L_1", "rx"): reach(-142, -150),
        ("al_arm_L_1", "rz"): [(0, 0), (0.14, 10), (0.6, 26), (0.7, -12, "hit"), (0.8, 0)],
        ("al_arm_L_2", "rx"): reach(20, 34),
        ("al_leg_L_1", "rx"): reach(44, 52),
        ("al_leg_L_2", "rx"): reach(26, 18),
    }), 0.8


CLIPS = {
    "HiveWarden": {"SpineVolley": (spine_volley, "Idle"), "BroodCall": (brood_call, "Idle")},
    "DuneLeviathan": {"SandPulse": (sand_pulse, "Chase")},
    "HeartOfTheHive": {"PoreSpit": (pore_spit, "Idle"), "Heartbeat": (heartbeat, "Idle")},
    "Mimic": {"Lunge": (mimic_lunge, "Walk")},
}


def rest_pose(bpy, arm, clip):
    action = next(entry for entry in bpy.data.actions if entry.name.split("|")[-1] == clip)
    arm.animation_data.action = action
    arm.animation_data.action_slot = action.slots[0]
    bpy.context.scene.frame_set(int(action.frame_range[0]))
    pose = {bone.name: (bone.location.copy(), bone.rotation_quaternion.copy(), bone.scale.copy()) for bone in arm.pose.bones}
    arm.animation_data.action = None
    return pose


def offset_at(tracks, bone, time):
    def read(channel, usual=0.0):
        keys = tracks.get((bone, channel))
        return value_at(keys, time) if keys else usual
    turn = mathutils.Euler([math.radians(read(axis)) for axis in ("rx", "ry", "rz")]).to_quaternion()
    return mathutils.Vector([read(axis) for axis in ("px", "py", "pz")]), turn, read("s", 1.0)


def in_bone_axes(bone, place, turn):
    facing = bone.bone.matrix_local.to_quaternion()
    return facing.inverted() @ place, facing.inverted() @ turn @ facing


def add_clips(bpy, arm, model):
    """Bakes the model's new clips as actions and returns their names."""
    if arm.animation_data is None:
        arm.animation_data_create()
    for clip, (make, rest) in CLIPS.get(model, {}).items():
        tracks, length = make()
        pose = rest_pose(bpy, arm, rest)
        unknown = {bone for bone, _ in tracks} - set(pose)
        if unknown:
            raise ValueError(f"{model} has no bones {sorted(unknown)}")
        action = bpy.data.actions.new(f"Armature|{clip}")
        arm.animation_data.action = action
        for frame in range(int(round(length * FPS)) + 1):
            for bone in arm.pose.bones:
                place, turn, size = offset_at(tracks, bone.name, frame / FPS)
                place, turn = in_bone_axes(bone, place, turn)
                start, facing, scale = pose[bone.name]
                bone.rotation_mode = "QUATERNION"
                bone.location, bone.scale = start + place, scale * size
                bone.rotation_quaternion = turn @ facing
                for channel in ("location", "rotation_quaternion", "scale"):
                    bone.keyframe_insert(channel, frame=frame)
        arm.animation_data.action = None
    return list(CLIPS.get(model, {}))

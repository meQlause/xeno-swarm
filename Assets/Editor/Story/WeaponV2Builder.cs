using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace ALS.Editor
{
    public static class WeaponV2Builder
    {
        private const string V2Folder = "Assets/Models/Weapons_v2/";
        private const string ControllerFolder = "Assets/Animation/Weapons";
        private const string LegacyFolder = "Assets/Prefabs/Art/";
        private const string PreviewPrefix = "__preview__";
        private const float TransitionSeconds = 0.05f;

        private static readonly Dictionary<string, string> _modelPaths = new Dictionary<string, string>
        {
            { "pistol", V2Folder + "Pistol/Pistol.fbx" },
            { "rifle", V2Folder + "Rifle/Rifle.fbx" },
            { "shotgun", V2Folder + "Shotgun/Shotgun.fbx" },
            { "launcher", V2Folder + "Launcher/Launcher.fbx" },
            { "railgun", V2Folder + "Railgun/Railgun.fbx" },
            { "flamer", V2Folder + "Flamer/Flamer.fbx" },
            { "arcgun", V2Folder + "ArcGun/ArcGun.fbx" },
            { "cryo", V2Folder + "Cryo/Cryo.fbx" },
            { "sawlauncher", V2Folder + "SawLauncher/SawLauncher.fbx" },
            { "minigun", V2Folder + "Minigun/Minigun.fbx" },
            { "minelayer", V2Folder + "MineLayer/MineLayer.fbx" },
            { "blackhole", V2Folder + "BlackHole/BlackHoleGrenade.fbx" },
            { "drone", V2Folder + "Drone/CompanionDrone.fbx" },
        };

        private static readonly Dictionary<string, string> _legacyArt = new Dictionary<string, string>
        {
            { "rifle", "LaserRifle" },
            { "shotgun", "Shotgun" },
            { "launcher", "RocketLauncher" },
            { "railgun", "Railgun" },
            { "flamer", "Flamer" },
        };

        [MenuItem("ALS/Weapons/Build Weapons V2 Controllers")]
        public static void BuildControllers()
        {
            Directory.CreateDirectory(ControllerFolder);
            foreach (var pair in _modelPaths)
            {
                BuildController(pair.Key, pair.Value);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static GameObject LoadWeaponModel(string weaponId)
        {
            if (_modelPaths.TryGetValue(weaponId, out var v2Path))
            {
                var v2Asset = AssetDatabase.LoadAssetAtPath<GameObject>(v2Path);
                if (v2Asset != null)
                {
                    return v2Asset;
                }
            }

            if (_legacyArt.TryGetValue(weaponId, out var legacyName))
            {
                return AssetDatabase.LoadAssetAtPath<GameObject>(LegacyFolder + legacyName + ".prefab");
            }

            return null;
        }

        private static void BuildController(string weaponId, string fbxPath)
        {
            var controllerPath = ControllerFolder + "/" + weaponId + ".controller";
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            AddParameters(controller);
            var clips = ExtractClips(fbxPath);
            WireStates(controller.layers[0].stateMachine, clips);
            EditorUtility.SetDirty(controller);
        }

        private static void AddParameters(AnimatorController controller)
        {
            controller.AddParameter("Fire", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Reload", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("IsCharging", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsSpinning", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsOverheated", AnimatorControllerParameterType.Bool);
        }

        private static Dictionary<string, AnimationClip> ExtractClips(string fbxPath)
        {
            var clips = new Dictionary<string, AnimationClip>(StringComparer.OrdinalIgnoreCase);
            var assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
            foreach (var asset in assets)
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith(PreviewPrefix, StringComparison.Ordinal))
                {
                    var key = NormalizeClipName(clip.name);
                    clips[key] = clip;
                }
            }

            return clips;
        }

        private static string NormalizeClipName(string rawName)
        {
            var separator = rawName.LastIndexOf('|');
            return separator >= 0 ? rawName.Substring(separator + 1) : rawName;
        }

        private static void WireStates(AnimatorStateMachine machine, Dictionary<string, AnimationClip> clips)
        {
            var idleClip = FindClip(clips, "Idle", null);
            var idle = machine.AddState("Idle");
            idle.motion = idleClip;
            machine.defaultState = idle;
            AddTriggerState(machine, idle, "Fire", FindClip(clips, "Fire", idleClip));
            AddTriggerState(machine, idle, "Reload", FindClip(clips, "Reload", idleClip));
            AddBoolState(machine, idle, new BoolState("ChargeUp", "IsCharging", FindClip(clips, "ChargeUp", idleClip)));
            AddBoolState(machine, idle, new BoolState("SpinUp", "IsSpinning", FindClip(clips, "SpinUp", idleClip)));
            AddBoolState(
                machine,
                idle,
                new BoolState("Overheat", "IsOverheated", FindClip(clips, "Overheat", idleClip))
            );
        }

        private static AnimationClip FindClip(
            Dictionary<string, AnimationClip> clips,
            string key,
            AnimationClip fallback
        )
        {
            return clips.TryGetValue(key, out var clip) ? clip : fallback;
        }

        private static void AddTriggerState(
            AnimatorStateMachine machine,
            AnimatorState idle,
            string name,
            AnimationClip clip
        )
        {
            var state = machine.AddState(name);
            state.motion = clip;
            var enter = machine.AddAnyStateTransition(state);
            enter.hasExitTime = false;
            enter.duration = TransitionSeconds;
            enter.AddCondition(AnimatorConditionMode.If, 0f, name);
            var exit = state.AddTransition(idle);
            exit.hasExitTime = true;
            exit.exitTime = 1f;
            exit.duration = TransitionSeconds;
        }

        private static void AddBoolState(AnimatorStateMachine machine, AnimatorState idle, BoolState spec)
        {
            var state = machine.AddState(spec.Name);
            state.motion = spec.Clip;
            var enter = idle.AddTransition(state);
            enter.hasExitTime = false;
            enter.duration = TransitionSeconds;
            enter.AddCondition(AnimatorConditionMode.If, 0f, spec.Parameter);
            var exit = state.AddTransition(idle);
            exit.hasExitTime = false;
            exit.duration = TransitionSeconds;
            exit.AddCondition(AnimatorConditionMode.IfNot, 0f, spec.Parameter);
        }

        private readonly struct BoolState
        {
            public BoolState(string name, string parameter, AnimationClip clip)
            {
                Name = name;
                Parameter = parameter;
                Clip = clip;
            }

            public string Name { get; }

            public string Parameter { get; }

            public AnimationClip Clip { get; }
        }
    }
}

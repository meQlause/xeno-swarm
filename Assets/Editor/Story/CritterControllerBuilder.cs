using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace ALS.Editor
{
    internal static class CritterControllerBuilder
    {
        private const string PreviewPrefix = "__preview__";
        private const float TransitionSeconds = 0.1f;

        public static void Build(string fbxPath, string controllerPath)
        {
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsFleeing", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsAirborne", AnimatorControllerParameterType.Bool);
            var clips = ExtractClips(fbxPath);
            WireStates(controller.layers[0].stateMachine, clips);
            EditorUtility.SetDirty(controller);
        }

        public static void VerifyExistingControllers()
        {
            var guids = AssetDatabase.FindAssets("t:AnimatorController", new[] { "Assets/Animation" });
            var modelGuids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Models" });
            var missing = 0;
            for (var index = 0; index < guids.Length; index++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[index]);
                var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
                missing += CountMissingMotions(controller, path);
            }

            Debug.Log(
                $"Verified {guids.Length} controllers across {modelGuids.Length} models ({missing} empty states)."
            );
        }

        private static List<AnimationClip> ExtractClips(string fbxPath)
        {
            var clips = new List<AnimationClip>();
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith(PreviewPrefix, StringComparison.Ordinal))
                {
                    clips.Add(clip);
                }
            }

            return clips;
        }

        private static void WireStates(AnimatorStateMachine machine, List<AnimationClip> clips)
        {
            if (clips.Count == 0)
            {
                return;
            }

            var idleClip = FindNamedClip(clips, "Idle") ?? clips[0];
            var idle = machine.AddState("Idle");
            idle.motion = idleClip;
            machine.defaultState = idle;
            var moveClip = FindNamedClip(clips, "Run") ?? FindNamedClip(clips, "Fly") ?? clips[clips.Count - 1];
            if (moveClip != idleClip)
            {
                AddSpeedState(machine, idle, moveClip);
            }

            var fleeClip = FindNamedClip(clips, "Flee");
            if (fleeClip != null && fleeClip != idleClip)
            {
                AddFleeState(machine, idle, fleeClip);
            }
        }

        private static AnimationClip FindNamedClip(List<AnimationClip> clips, string token)
        {
            for (var index = 0; index < clips.Count; index++)
            {
                if (clips[index].name.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return clips[index];
                }
            }

            return null;
        }

        private static void AddSpeedState(AnimatorStateMachine machine, AnimatorState idle, AnimationClip clip)
        {
            var state = machine.AddState("Move");
            state.motion = clip;
            var enter = idle.AddTransition(state);
            enter.hasExitTime = false;
            enter.duration = TransitionSeconds;
            enter.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            var exit = state.AddTransition(idle);
            exit.hasExitTime = false;
            exit.duration = TransitionSeconds;
            exit.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        }

        private static void AddFleeState(AnimatorStateMachine machine, AnimatorState idle, AnimationClip clip)
        {
            var state = machine.AddState("Flee");
            state.motion = clip;
            var enter = idle.AddTransition(state);
            enter.hasExitTime = false;
            enter.duration = TransitionSeconds;
            enter.AddCondition(AnimatorConditionMode.If, 0f, "IsFleeing");
            var exit = state.AddTransition(idle);
            exit.hasExitTime = false;
            exit.duration = TransitionSeconds;
            exit.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsFleeing");
        }

        private static int CountMissingMotions(AnimatorController controller, string path)
        {
            var missing = 0;
            foreach (var layer in controller.layers)
            {
                foreach (var childState in layer.stateMachine.states)
                {
                    if (childState.state.motion == null)
                    {
                        missing++;
                        Debug.LogWarning($"Missing motion on {path} state {childState.state.name}");
                    }
                }
            }

            return missing;
        }
    }
}

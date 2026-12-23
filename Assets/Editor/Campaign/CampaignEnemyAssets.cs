using System;
using System.Collections.Generic;
using System.IO;
using ALS.Enemies;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ALS.Editor.Campaign
{
    public static class CampaignEnemyAssets
    {
        private const float ReturnTransitionSeconds = 0.05f;
        private static readonly string[] _walkAliases = { "Walk", "Run", "Fly", "Drift", "Prowl", "Idle" };
        private static readonly string[] _attackAliases =
        {
            "Attack",
            "Spit",
            "Dive",
            "Slam",
            "Reach",
            "Lunge",
            "Scream",
        };
        private static readonly string[] _hitAliases = { "Hit", "Stagger" };
        private static readonly string[] _deathAliases = { "Death", "Burst" };
        private static readonly string[] _cueNames =
        {
            "Submerge",
            "Emerge",
            "Disguised",
            "Transform",
            "Prowl",
            "Lunge",
            "Retreat",
            "Scream",
        };

        [MenuItem("ALS/Campaign/Bind Enemy Animators")]
        public static void BindAll()
        {
            BuildControllers();
            for (var chapter = 2; chapter <= 8; chapter++)
            {
                var json = File.ReadAllText($"Builds/Campaign/Ch{chapter}.json");
                var plan = JsonUtility.FromJson<CampaignSceneData>(json);
                var scene = EditorSceneManager.OpenScene(plan.MainScene, OpenSceneMode.Single);
                var spawner = Object.FindAnyObjectByType<BurrowSpawner>(FindObjectsInactive.Include);
                if (spawner != null)
                {
                    Configure(spawner);
                    EditorSceneManager.SaveScene(scene);
                }
            }

            AssetDatabase.SaveAssets();
        }

        internal static void BuildControllers()
        {
            Directory.CreateDirectory("Assets/Animation/Art");
            foreach (StoryEnemyKind kind in Enum.GetValues(typeof(StoryEnemyKind)))
            {
                if (kind != StoryEnemyKind.Crawler)
                {
                    BuildController(kind);
                }
            }
        }

        internal static void Configure(BurrowSpawner spawner)
        {
            var names = (StoryEnemyKind[])Enum.GetValues(typeof(StoryEnemyKind));
            var models = Array.ConvertAll(names, Load);
            using var serialized = new SerializedObject(spawner);
            CampaignSerialized.References(serialized, "_chapterModels", models);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void WriteKinds(SerializedObject zone, string[] names)
        {
            var kinds = zone.FindProperty("_enemyKinds");
            kinds.arraySize = names?.Length ?? 0;
            for (var index = 0; index < kinds.arraySize; index++)
            {
                Enum.TryParse<StoryEnemyKind>(names[index], true, out var kind);
                kinds.GetArrayElementAtIndex(index).enumValueIndex = (int)kind;
            }
        }

        private static GameObject Load(StoryEnemyKind kind)
        {
            return kind == StoryEnemyKind.Crawler
                ? null
                : AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Art/{kind}.prefab")
                    ?? AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Models/{kind}/{kind}.fbx");
        }

        private static void BuildController(StoryEnemyKind kind)
        {
            var clips = CampaignClips.Extract($"Assets/Models/{kind}/{kind}.fbx");
            if (clips.Count == 0)
            {
                return;
            }

            var path = $"Assets/Animation/Art/{kind}.controller";
            var controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(path)
                ?? AnimatorController.CreateAnimatorControllerAtPath(path);
            var machine = controller.layers[0].stateMachine;
            foreach (var child in machine.states)
            {
                machine.RemoveState(child.state);
            }

            var walk = AddState(machine, "Walk", CampaignClips.Find(clips, _walkAliases), null);
            machine.defaultState = walk;
            AddState(machine, "Attack", CampaignClips.Find(clips, _attackAliases) ?? walk.motion, walk);
            AddState(machine, "Hit", CampaignClips.Find(clips, _hitAliases) ?? walk.motion, walk);
            AddState(machine, "Death", CampaignClips.Find(clips, _deathAliases) ?? walk.motion, null);
            AddCues(machine, clips, walk);
            EditorUtility.SetDirty(controller);
            EnsurePrefabController(kind, controller);
        }

        private static void AddCues(
            AnimatorStateMachine machine,
            Dictionary<string, AnimationClip> clips,
            AnimatorState walk
        )
        {
            foreach (var cueName in _cueNames)
            {
                if (clips.TryGetValue(cueName, out var clip))
                {
                    AddState(machine, cueName, clip, clip.isLooping ? null : walk);
                }
            }
        }

        private static void EnsurePrefabController(StoryEnemyKind kind, AnimatorController controller)
        {
            var prefabPath = $"Assets/Prefabs/Art/{kind}.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                return;
            }

            var animator = prefab.GetComponentInChildren<Animator>(true);
            if (animator != null && animator.runtimeAnimatorController == controller && !animator.applyRootMotion)
            {
                return;
            }

            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            var target = root.GetComponentInChildren<Animator>(true) ?? root.AddComponent<Animator>();
            target.runtimeAnimatorController = controller;
            target.applyRootMotion = false;
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static AnimatorState AddState(
            AnimatorStateMachine machine,
            string name,
            Motion motion,
            AnimatorState next
        )
        {
            var state = machine.AddState(name);
            state.motion = motion;
            if (next != null)
            {
                var exit = state.AddTransition(next);
                exit.hasExitTime = true;
                exit.exitTime = 1f;
                exit.duration = ReturnTransitionSeconds;
                exit.hasFixedDuration = true;
            }

            return state;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using ALS.Enemies;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignBossAssets
    {
        private const string TemplateData = "Assets/Data/Enemies/BroodTitan.asset";

        private static readonly string[] _models =
        {
            "BroodTitan",
            "MycoMother",
            "DuneLeviathan",
            "HiveWarden",
            string.Empty,
            "TheRememberer",
            "HeartOfTheHive",
        };

        internal static void Configure(CampaignSceneData plan, BossSpawner spawner)
        {
            var name = _models[plan.Index - 2];
            if (string.IsNullOrEmpty(name) || plan.Index == 2)
            {
                return;
            }

            var modelPath = $"Assets/Models/{name}/{name}.fbx";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            using var serialized = new SerializedObject(spawner);
            var prefab = (BossController)serialized.FindProperty("_bossPrefab").objectReferenceValue;
            var motions = MotionController(plan, prefab, modelPath);
            CampaignSerialized.Reference(serialized, "_storyModel", model);
            CampaignSerialized.Reference(serialized, "_storyAnimator", motions);
            CampaignSerialized.Reference(serialized, "_data", BossData(plan, name));
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static BossData BossData(CampaignSceneData plan, string label)
        {
            var path = $"{plan.DataFolder}/Boss.asset";
            var data = AssetDatabase.LoadAssetAtPath<BossData>(path);
            if (data == null)
            {
                AssetDatabase.CopyAsset(TemplateData, path);
                data = AssetDatabase.LoadAssetAtPath<BossData>(path);
            }

            using var properties = new SerializedObject(data);
            CampaignSerialized.Text(properties, "_displayName", label);
            var tuning = Tuning(plan.Index);
            properties.FindProperty("_speed").floatValue = tuning.x;
            properties.FindProperty("_stomp._radius").floatValue = tuning.y;
            properties.FindProperty("_spit._count").intValue = Mathf.RoundToInt(tuning.z);
            properties.FindProperty("_summonCount").intValue = Mathf.RoundToInt(tuning.w);
            properties.ApplyModifiedPropertiesWithoutUndo();
            return data;
        }

        private static RuntimeAnimatorController MotionController(
            CampaignSceneData plan,
            BossController prefab,
            string modelPath
        )
        {
            var source = prefab.GetComponentInChildren<Animator>(true).runtimeAnimatorController;
            var clips = AssetDatabase
                .LoadAllAssetsAtPath(modelPath)
                .OfType<AnimationClip>()
                .Where(clip => !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                .ToArray();
            if (source == null || clips.Length == 0)
            {
                return null;
            }

            var path = $"{plan.DataFolder}/Boss.overrideController";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(path);
            if (controller == null)
            {
                controller = new AnimatorOverrideController(source);
                AssetDatabase.CreateAsset(controller, path);
            }

            ApplyMotions(controller, clips);
            return controller;
        }

        private static void ApplyMotions(AnimatorOverrideController controller, AnimationClip[] source)
        {
            var entries = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            controller.GetOverrides(entries);
            for (var index = 0; index < entries.Count; index++)
            {
                var clip = entries[index].Key;
                var aliases = Aliases(clip.name);
                var matching = aliases
                    .Select(alias => FindClip(source, alias))
                    .FirstOrDefault(candidate => candidate != null);
                entries[index] = new KeyValuePair<AnimationClip, AnimationClip>(clip, matching ?? source[0]);
            }

            controller.ApplyOverrides(entries);
            EditorUtility.SetDirty(controller);
        }

        private static AnimationClip FindClip(AnimationClip[] source, string alias)
        {
            return source.FirstOrDefault(item => item.name.Contains(alias, StringComparison.OrdinalIgnoreCase));
        }

        private static string[] Aliases(string name)
        {
            if (name.Contains("walk", StringComparison.OrdinalIgnoreCase))
            {
                return new[] { "walk", "crawl", "move", "idle" };
            }

            var actions = new[] { "roar", "stomp", "spit", "spawn", "death" };
            var exact = actions.FirstOrDefault(action => name.Contains(action, StringComparison.OrdinalIgnoreCase));
            return exact == null ? new[] { name, "idle" } : new[] { exact, "attack", "idle" };
        }

        private static Vector4 Tuning(int chapter)
        {
            return chapter switch
            {
                3 => new Vector4(0.75f, 6f, 5, 12),
                4 => new Vector4(4.6f, 8f, 3, 4),
                5 => new Vector4(2.7f, 9f, 5, 8),
                7 => new Vector4(1.65f, 6f, 7, 6),
                _ => new Vector4(0f, 11f, 8, 10),
            };
        }
    }
}

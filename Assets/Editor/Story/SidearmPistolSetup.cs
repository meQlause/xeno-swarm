using System;
using ALS.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ALS.Editor
{
    public static class SidearmPistolSetup
    {
        private const string WeaponsFolder = "Assets/Data/Weapons";
        private const string BlasterPath = WeaponsFolder + "/PlasmaBlaster.asset";
        private const string SidearmPath = WeaponsFolder + "/SidearmPistol.asset";
        private const string VisualName = "SidearmPistol";

        private static readonly string[] _storyScenes =
        {
            "Assets/Scenes/Story/Ch1_Wreck.unity",
            "Assets/Scenes/Story/Ch2_WhisperingCanyon.unity",
            "Assets/Scenes/Story/Ch3_SporeMarsh.unity",
            "Assets/Scenes/Story/Ch4_GlassDesert.unity",
            "Assets/Scenes/Story/Ch5_HiveTunnels.unity",
            "Assets/Scenes/Story/Ch6_IceOutpost.unity",
            "Assets/Scenes/Story/Ch7_SunkenLab.unity",
            "Assets/Scenes/Story/Ch8_LastLight.unity",
        };

        [MenuItem("ALS/Story/Setup Sidearm Pistol & Categories")]
        public static void ApplyAll()
        {
            UpdateCatalog(WeaponDataBuilder.Build());
            BuildSidearmData();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            foreach (var scenePath in _storyScenes)
            {
                UpdateScene(scenePath);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("ALS/Story/Apply All Overhaul")]
        public static void ApplyAllOverhaul()
        {
            ApplyAll();
            HudLayoutBuilder.ApplyAll();
            DifficultyTuner.ApplyAll();
        }

        private static void UpdateCatalog(WeaponCatalog catalog)
        {
            var serialized = new SerializedObject(catalog);
            serialized.FindProperty("_pistolTitle").stringValue = "Sidearm Pistol";
            serialized.FindProperty("_pistolCategory").enumValueIndex = (int)WeaponCategory.Sidearm;
            serialized.FindProperty("_pistolMagazineSize").intValue = 8;
            serialized.FindProperty("_pistolMaxReserve").intValue = 64;
            serialized.FindProperty("_pistolReloadSeconds").floatValue = 1.5f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
        }

        private static WeaponData BuildSidearmData()
        {
            var blaster =
                AssetDatabase.LoadAssetAtPath<WeaponData>(BlasterPath)
                ?? throw new InvalidOperationException("Missing " + BlasterPath);
            var sidearm = AssetDatabase.LoadAssetAtPath<WeaponData>(SidearmPath);
            if (sidearm == null)
            {
                sidearm = Object.Instantiate(blaster);
                AssetDatabase.CreateAsset(sidearm, SidearmPath);
            }
            else
            {
                EditorUtility.CopySerialized(blaster, sidearm);
            }

            sidearm.name = VisualName;
            WeaponDataBuilder.Apply(sidearm, SidearmValues());
            EditorUtility.SetDirty(sidearm);
            return sidearm;
        }

        private static (string, float)[] SidearmValues() =>
            new[]
            {
                ("_damage", 14f),
                ("_fireRate", 2.2f),
                ("_boltSpeed", 42f),
                ("_range", 16f),
                ("_spreadDegrees", 1.5f),
                ("_blastRadius", 0f),
                ("_staggerDistance", 0.6f),
                ("_staggerSeconds", 0.6f),
            };

        private static void UpdateScene(string scenePath)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var sidearm = AssetDatabase.LoadAssetAtPath<WeaponData>(SidearmPath);
            var pistol = WeaponV2Builder.LoadWeaponModel("pistol");
            var mount = FindIn<WeaponMount>(scene);
            var models = mount.transform.parent.GetComponentInChildren<HeavyModels>(true);
            var mountSerialized = new SerializedObject(mount);
            mountSerialized.FindProperty("_data").objectReferenceValue = sidearm;
            mountSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(mount);
            ReplacePistolVisual(models, pistol);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void ReplacePistolVisual(HeavyModels models, GameObject pistolPrefab)
        {
            var visual = EnsurePistolVisual(models.transform, pistolPrefab);
            var serialized = new SerializedObject(models);
            var parts = serialized.FindProperty("_pistolParts");
            DeactivateOldParts(parts, visual);
            parts.arraySize = 1;
            parts.GetArrayElementAtIndex(0).objectReferenceValue = visual;
            serialized.FindProperty("_pistolAnimator").objectReferenceValue = null;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(models);
        }

        private static GameObject EnsurePistolVisual(Transform parent, GameObject pistolPrefab)
        {
            for (var index = parent.childCount - 1; index >= 0; index--)
            {
                var child = parent.GetChild(index);
                if (child.name.StartsWith(VisualName, StringComparison.Ordinal))
                {
                    Object.DestroyImmediate(child.gameObject);
                }
            }

            var visual = (GameObject)PrefabUtility.InstantiatePrefab(pistolPrefab, parent);
            visual.name = VisualName;
            ResetTransform(visual.transform);
            visual.SetActive(true);
            return visual;
        }

        private static void ResetTransform(Transform target)
        {
            var reference = target.parent != null ? target.parent.Find("rifle") : null;
            if (reference != null)
            {
                target.localPosition = reference.localPosition;
                target.localRotation = reference.localRotation;
                target.localScale = reference.localScale;
                return;
            }

            target.localPosition = new Vector3(0f, -0.2725f, -0.0088f);
            target.localRotation = Quaternion.Euler(90f, 0f, 0f);
            target.localScale = Vector3.one * 0.8f;
        }

        private static void DeactivateOldParts(SerializedProperty parts, GameObject keep)
        {
            for (var index = 0; index < parts.arraySize; index++)
            {
                var part = parts.GetArrayElementAtIndex(index).objectReferenceValue as GameObject;
                if (part != null && part != keep)
                {
                    part.SetActive(false);
                    EditorUtility.SetDirty(part);
                }
            }
        }

        private static TComponent FindIn<TComponent>(Scene scene)
            where TComponent : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<TComponent>(true);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}

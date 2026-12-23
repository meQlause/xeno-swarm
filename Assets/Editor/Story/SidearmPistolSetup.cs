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
        private const string SceneFolder = "Assets/Scenes/Story/";
        private const string BlasterPath = WeaponsFolder + "/PlasmaBlaster.asset";
        private const string SidearmPath = WeaponsFolder + "/SidearmPistol.asset";
        private const string VisualName = "SidearmPistol";

        private static readonly string[] _storyScenes =
        {
            "Ch1_Wreck",
            "Ch2_WhisperingCanyon",
            "Ch3_SporeMarsh",
            "Ch4_GlassDesert",
            "Ch5_HiveTunnels",
            "Ch6_IceOutpost",
            "Ch7_SunkenLab",
            "Ch8_LastLight",
        };

        [MenuItem("ALS/Story/Setup Sidearm Pistol & Categories")]
        public static void ApplyAll()
        {
            UpdateCatalog(WeaponDataBuilder.Build());
            BuildSidearmData();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            foreach (var sceneName in _storyScenes)
            {
                UpdateScene(SceneFolder + sceneName + ".unity");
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

        private static void BuildSidearmData()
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
            ReplacePistolVisual(models, pistol, mount.transform);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void ReplacePistolVisual(HeavyModels models, GameObject pistolPrefab, Transform mountTransform)
        {
            var visual = EnsurePistolVisual(models.transform, pistolPrefab, mountTransform);
            var serialized = new SerializedObject(models);
            var parts = serialized.FindProperty("_pistolParts");
            DeactivateOldParts(parts, visual);
            parts.arraySize = 1;
            parts.GetArrayElementAtIndex(0).objectReferenceValue = visual;
            serialized.FindProperty("_pistolAnimator").objectReferenceValue = null;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(models);
        }

        private static GameObject EnsurePistolVisual(
            Transform parent,
            GameObject pistolPrefab,
            Transform mountTransform
        )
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
            var facing = mountTransform.rotation * WeaponV2Builder.SocketTurn;
            visual.transform.SetPositionAndRotation(mountTransform.position, facing);
            visual.transform.localScale = Vector3.one;
            visual.SetActive(true);
            SidearmScaleGuard.NormalizeAndValidate(visual);
            return visual;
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

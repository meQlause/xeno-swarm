using System.IO;
using ALS.Critters;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace ALS.Editor
{
    public static class CritterAndAnimBuilder
    {
        private const string ModelFolder = "Assets/Models/KitCritters/";
        private const string ControllerFolder = "Assets/Animation/Critters/";
        private const string PrefabFolder = "Assets/Prefabs/Critters/";
        private const string DataFolder = "Assets/Data/Critters/";

        private static readonly string[] _critterNames =
        {
            "Critter_Scavenger",
            "Critter_FlockFlyer",
            "Critter_Hopper",
            "Critter_Skitter_Hive",
        };

        [MenuItem("ALS/World/Build Living World Assets & Controllers")]
        public static void BuildAll()
        {
            Directory.CreateDirectory(ControllerFolder);
            Directory.CreateDirectory(PrefabFolder);
            Directory.CreateDirectory(DataFolder);
            for (var index = 0; index < _critterNames.Length; index++)
            {
                var name = _critterNames[index];
                CritterControllerBuilder.Build(ModelFolder + name + ".fbx", ControllerFolder + name + ".controller");
            }

            var scavengerData = CreateCritterData("ScavengerData", 45f, 7f, 8f);
            var flockData = CreateCritterData("FlockFlyerData", 45f, 6f, 8f);
            BuildScavengerPrefab(scavengerData);
            BuildFlockFlyerPrefabs(flockData);
            CritterControllerBuilder.VerifyExistingControllers();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static CritterData CreateCritterData(
            string assetName,
            float cullDistance,
            float fleeSpeed,
            float fleeRadius
        )
        {
            var path = DataFolder + assetName + ".asset";
            var data = AssetDatabase.LoadAssetAtPath<CritterData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<CritterData>();
                AssetDatabase.CreateAsset(data, path);
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("_cullDistance").floatValue = cullDistance;
            serialized.FindProperty("_fleeSpeed").floatValue = fleeSpeed;
            serialized.FindProperty("_fleeRadius").floatValue = fleeRadius;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
            return data;
        }

        private static void BuildScavengerPrefab(CritterData data)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelFolder + "Critter_Scavenger.fbx");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                ControllerFolder + "Critter_Scavenger.controller"
            );
            var root = model != null ? Object.Instantiate(model) : new GameObject("ScavengerCritter");
            StripCamerasAndLights(root);
            root.name = "ScavengerCritter";
            root.layer = LayerMask.NameToLayer("Enemy");
            var collider = root.AddComponent<SphereCollider>();
            collider.center = new Vector3(0f, 0.5f, 0f);
            collider.radius = 0.7f;
            var animDriver = AttachAnimator(root, controller);
            var critter = root.AddComponent<ScavengerCritter>();
            WireObject(critter, "_data", data);
            WireObject(critter, "_anim", animDriver);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "ScavengerCritter.prefab");
            Object.DestroyImmediate(root);
        }

        private static void BuildFlockFlyerPrefabs(CritterData data)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelFolder + "Critter_FlockFlyer.fbx");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                ControllerFolder + "Critter_FlockFlyer.controller"
            );
            var member = model != null ? Object.Instantiate(model) : new GameObject("FlockFlyerMember");
            StripCamerasAndLights(member);
            member.name = "FlockFlyerMember";
            AttachAnimator(member, controller);
            var memberPrefab = PrefabUtility.SaveAsPrefabAsset(member, PrefabFolder + "FlockFlyerMember.prefab");
            Object.DestroyImmediate(member);
            var groupRoot = new GameObject("FlockFlyer");
            var group = groupRoot.AddComponent<FlockCritterGroup>();
            WireObject(group, "_data", data);
            WireObject(group, "_memberPrefab", memberPrefab);
            PrefabUtility.SaveAsPrefabAsset(groupRoot, PrefabFolder + "FlockFlyer.prefab");
            Object.DestroyImmediate(groupRoot);
        }

        private static void StripCamerasAndLights(GameObject root)
        {
            foreach (var camera in root.GetComponentsInChildren<Camera>(true))
            {
                Object.DestroyImmediate(camera.gameObject);
            }

            foreach (var light in root.GetComponentsInChildren<Light>(true))
            {
                Object.DestroyImmediate(light.gameObject);
            }
        }

        private static CritterAnimDriver AttachAnimator(GameObject root, AnimatorController controller)
        {
            var animator = root.GetComponentInChildren<Animator>() ?? root.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            var driver = root.AddComponent<CritterAnimDriver>();
            WireObject(driver, "_animator", animator);
            return driver;
        }

        private static void WireObject(Object target, string fieldName, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(fieldName).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

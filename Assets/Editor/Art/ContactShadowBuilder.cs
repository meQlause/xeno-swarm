using ALS.Enemies;
using ALS.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Editor.Art
{
    public static class ContactShadowBuilder
    {
        private const string ShadowName = "ContactShadow";
        private const float FootprintPadding = 1.15f;
        private const float GroundLift = 0.04f;

        private static readonly string[] _actorPrefabs =
        {
            "Assets/Prefabs/Enemies/XenoCrawler.prefab",
            "Assets/Prefabs/Enemies/BroodTitan.prefab",
            "Assets/Prefabs/Art/CraterKit/Critter_Grazer.prefab",
            "Assets/Prefabs/Art/CraterKit/Critter_Skitter.prefab",
            "Assets/Prefabs/Critters/ScavengerCritter.prefab",
        };

        private static readonly string[] _skinPrefabs =
        {
            "Assets/Prefabs/Art/Burrower.prefab",
            "Assets/Prefabs/Art/Carapace.prefab",
            "Assets/Prefabs/Art/HiveWarden.prefab",
            "Assets/Prefabs/Art/Hollow.prefab",
            "Assets/Prefabs/Art/Mimic.prefab",
            "Assets/Prefabs/Art/MycoMother.prefab",
            "Assets/Prefabs/Art/Spitter.prefab",
            "Assets/Prefabs/Art/Stalker.prefab",
            "Assets/Prefabs/Art/TheRememberer.prefab",
        };

        private static readonly string[] _playerScenes =
        {
            "Assets/Scenes/CrashSite.unity",
            "Assets/Scenes/Story/Ch1_Wreck.unity",
            "Assets/Scenes/Story/Ch2_WhisperingCanyon.unity",
            "Assets/Scenes/Story/Ch3_SporeMarsh.unity",
            "Assets/Scenes/Story/Ch4_GlassDesert.unity",
            "Assets/Scenes/Story/Ch5_HiveTunnels.unity",
            "Assets/Scenes/Story/Ch6_IceOutpost.unity",
            "Assets/Scenes/Story/Ch7_SunkenLab.unity",
            "Assets/Scenes/Story/Ch8_LastLight.unity",
        };

        [MenuItem("ALS/Art/Add Contact Shadows")]
        public static void ApplyAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var openScenePath = EditorSceneManager.GetActiveScene().path;
            var material = ContactShadowAssets.LoadOrCreateMaterial();
            foreach (var prefabPath in _actorPrefabs)
            {
                EditPrefab(prefabPath, root => WireCrawler(root, Attach(root, material)));
            }

            foreach (var prefabPath in _skinPrefabs)
            {
                EditPrefab(prefabPath, Strip);
            }

            foreach (var scenePath in _playerScenes)
            {
                AttachToScenePlayer(scenePath, material);
            }

            AssetDatabase.SaveAssets();
            if (!string.IsNullOrEmpty(openScenePath))
            {
                EditorSceneManager.OpenScene(openScenePath, OpenSceneMode.Single);
            }
        }

        private static void AttachToScenePlayer(string scenePath, Material material)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            foreach (var player in Object.FindObjectsByType<PlayerController>())
            {
                Attach(player.gameObject, material);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void EditPrefab(string prefabPath, System.Action<GameObject> edit)
        {
            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            edit(root);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void Strip(GameObject root)
        {
            var existing = root.transform.Find(ShadowName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }
        }

        private static void WireCrawler(GameObject root, GameObject shadow)
        {
            if (!root.TryGetComponent<CrawlerController>(out var crawler))
            {
                return;
            }

            var serialized = new SerializedObject(crawler);
            serialized.FindProperty("_contactShadow").objectReferenceValue = shadow;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject Attach(GameObject root, Material material)
        {
            var existing = root.transform.Find(ShadowName);
            var shadow = existing != null ? existing.gameObject : CreateShadow(root.transform, material);
            var rootScale = root.transform.lossyScale;
            var diameter = ContactShadowShape.DiameterFor(FootprintOf(root), FootprintPadding);
            shadow.transform.localPosition = new Vector3(0f, GroundLift / Mathf.Max(rootScale.y, 0.0001f), 0f);
            shadow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            shadow.transform.localScale = new Vector3(diameter / rootScale.x, diameter / rootScale.z, 1f);
            shadow.GetComponent<MeshRenderer>().sharedMaterial = material;
            return shadow;
        }

        private static GameObject CreateShadow(Transform parent, Material material)
        {
            var shadow = new GameObject(ShadowName);
            shadow.transform.SetParent(parent, false);
            shadow.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            var renderer = shadow.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return shadow;
        }

        private static Vector3 FootprintOf(GameObject root)
        {
            var hasBounds = false;
            var bounds = new Bounds(root.transform.position, Vector3.zero);
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(false))
            {
                if (renderer.name == ShadowName || !(renderer is SkinnedMeshRenderer || renderer is MeshRenderer))
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = renderer.bounds;
                    hasBounds = true;
                }

                bounds.Encapsulate(renderer.bounds);
            }

            return bounds.size;
        }
    }
}

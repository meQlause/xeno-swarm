using System;
using ALS.Game;
using ALS.Map;
using ALS.Progression;
using ALS.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ALS.Editor
{
    public static class WaveWeaponSetup
    {
        private const string ScenePath = "Assets/Scenes/CrashSite.unity";
        private const string SidearmPath = "Assets/Data/Weapons/SidearmPistol.asset";
        private const string BoltPath = "Assets/Prefabs/Weapons/PlasmaBolt.prefab";
        private const string AmmoPath = "Assets/Prefabs/Progression/Loot/AmmoPickup.prefab";
        private const string PodPath = "Assets/Prefabs/Map/SupplyDropPod.prefab";
        private const string IconPath = "Assets/UI/Sprites/Icons/UI_Weapon_Laser.png";
        private const string FxFolder = "Assets/VFX/Prefabs/";
        private const string VisualName = "SidearmPistol";

        [MenuItem("ALS/Wave/Wire Wave Mode Weapons & Supply Pod")]
        public static void ApplyAll()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var catalog = WeaponDataBuilder.Build();
            var feel = HeavyAudioBuilder.Build();
            HeavyAudioBuilder.BuildWorld();
            var sidearm =
                Load<WeaponData>(SidearmPath) ?? throw new InvalidOperationException("Missing " + SidearmPath);
            var bootstrap = FindIn<GameBootstrap>(scene);
            var weaponMount = FindIn<WeaponMount>(scene);
            WireSidearm(weaponMount, sidearm);
            var heavyModels = EnsureHeavyModels(weaponMount);
            var heavyMount = EnsureHeavyMount(bootstrap.transform, catalog);
            var arsenal = EnsureArsenal(bootstrap, heavyMount, heavyModels);
            UiFactory.Wire(arsenal, "_catalog", catalog);
            UiFactory.Wire(arsenal, "_heavyFeel", feel);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void WireSidearm(WeaponMount mount, WeaponData sidearm)
        {
            UiFactory.Wire(mount, "_data", sidearm);
            foreach (var mesh in mount.GetComponentsInChildren<MeshRenderer>(true))
            {
                mesh.gameObject.SetActive(false);
                EditorUtility.SetDirty(mesh.gameObject);
            }
        }

        private static HeavyModels EnsureHeavyModels(WeaponMount mount)
        {
            var parent = mount.transform.parent;
            var models = parent.GetComponentInChildren<HeavyModels>(true);
            if (models == null)
            {
                var holder = new GameObject("HeavyModels");
                holder.transform.SetParent(parent, false);
                models = holder.AddComponent<HeavyModels>();
            }

            var facing = mount.transform.rotation * WeaponV2Builder.SocketTurn;
            models.transform.SetPositionAndRotation(mount.transform.position, facing);
            models.transform.localScale = Vector3.one;
            var recoil = models.GetComponent<WeaponRecoilRig>() ?? models.gameObject.AddComponent<WeaponRecoilRig>();
            UiFactory.Wire(recoil, "_target", models.transform);
            var pistolVisual = PlaceChild(models.transform, "pistol", true);
            SidearmScaleGuard.NormalizeAndValidate(pistolVisual);
            WireHeavyModelEntries(models, pistolVisual, recoil);
            return models;
        }

        private static void WireHeavyModelEntries(HeavyModels models, GameObject pistolVisual, WeaponRecoilRig recoil)
        {
            var specs = HeavySpecsExtra.Combined();
            var serialized = new SerializedObject(models);
            var entries = serialized.FindProperty("_models");
            entries.arraySize = specs.Length;
            for (var index = 0; index < specs.Length; index++)
            {
                var weaponId = specs[index].WeaponId;
                var visual = PlaceChild(models.transform, weaponId, false);
                var entry = entries.GetArrayElementAtIndex(index);
                entry.FindPropertyRelative("_weaponId").stringValue = weaponId;
                entry.FindPropertyRelative("_model").objectReferenceValue = visual;
            }

            var parts = serialized.FindProperty("_pistolParts");
            parts.arraySize = 1;
            parts.GetArrayElementAtIndex(0).objectReferenceValue = pistolVisual;
            serialized.FindProperty("_pistolAnimator").objectReferenceValue = null;
            serialized.FindProperty("_recoil").objectReferenceValue = recoil;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(models);
        }

        private static GameObject PlaceChild(Transform parent, string weaponId, bool isActive)
        {
            var childName = weaponId == "pistol" ? VisualName : weaponId;
            for (var index = parent.childCount - 1; index >= 0; index--)
            {
                var child = parent.GetChild(index);
                if (child.name.StartsWith(childName, StringComparison.Ordinal))
                {
                    Object.DestroyImmediate(child.gameObject);
                }
            }

            var prefab = WeaponV2Builder.LoadWeaponModel(weaponId);
            var instance =
                prefab != null
                    ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent)
                    : new GameObject(childName);
            instance.name = childName;
            instance.transform.SetParent(parent, false);
            instance.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            instance.transform.localScale = Vector3.one;
            instance.SetActive(isActive);
            return instance;
        }

        private static HeavyMount EnsureHeavyMount(Transform root, WeaponCatalog catalog)
        {
            var mount = root.GetComponentInChildren<HeavyMount>(true);
            if (mount == null)
            {
                var host = new GameObject("HeavyMount");
                host.transform.SetParent(root, false);
                mount = host.AddComponent<HeavyMount>();
            }

            UiFactory.Wire(mount, "_catalog", catalog);
            UiFactory.Wire(mount, "_boltPrefab", Load<PlasmaBolt>(BoltPath));
            UiFactory.Wire(mount, "_grenadePrefab", WeaponPrefabBuilder.BuildGrenade());
            UiFactory.Wire(mount, "_muzzleEffectPrefab", Particle("VFX_MuzzleFlash"));
            UiFactory.Wire(mount, "_hitEffectPrefab", Particle("VFX_PlasmaHit"));
            UiFactory.Wire(mount, "_blastEffectPrefab", Particle("VFX_BarrelExplosion"));
            return mount;
        }

        private static WaveArsenal EnsureArsenal(
            GameBootstrap bootstrap,
            HeavyMount heavyMount,
            HeavyModels heavyModels
        )
        {
            var arsenal = bootstrap.GetComponent<WaveArsenal>() ?? bootstrap.gameObject.AddComponent<WaveArsenal>();
            UiFactory.Wire(arsenal, "_heavyMount", heavyMount);
            UiFactory.Wire(arsenal, "_heavyModels", heavyModels);
            UiFactory.Wire(arsenal, "_ammoPrefab", Load<AmmoPickup>(AmmoPath));
            UiFactory.Wire(arsenal, "_podPrefab", Load<SupplyDropPod>(PodPath));
            UiFactory.Wire(arsenal, "_weaponCardIcon", Load<Sprite>(IconPath));
            var specs = HeavySpecsExtra.Combined();
            var serialized = new SerializedObject(arsenal);
            var entries = serialized.FindProperty("_podModels");
            entries.arraySize = specs.Length;
            for (var index = 0; index < specs.Length; index++)
            {
                var weaponId = specs[index].WeaponId;
                var entry = entries.GetArrayElementAtIndex(index);
                entry.FindPropertyRelative("_weaponId").stringValue = weaponId;
                entry.FindPropertyRelative("_model").objectReferenceValue = WeaponV2Builder.LoadWeaponModel(weaponId);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(arsenal);
            return arsenal;
        }

        private static TAsset Load<TAsset>(string path)
            where TAsset : Object => AssetDatabase.LoadAssetAtPath<TAsset>(path);

        private static ParticleSystem Particle(string particleName) =>
            Load<GameObject>(FxFolder + particleName + ".prefab").GetComponent<ParticleSystem>();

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

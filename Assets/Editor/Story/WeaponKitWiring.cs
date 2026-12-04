using ALS.Game;
using ALS.Weapons;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class WeaponKitWiring
    {
        private const string FxFolder = "Assets/VFX/Prefabs/";
        private const string BoltPath = "Assets/Prefabs/Weapons/PlasmaBolt.prefab";

        public static void Wire(StoryKit kit, WeaponCatalog catalog)
        {
            UiFactory.Wire(kit, "_catalog", catalog);
            UiFactory.WireAll(kit, "_tracks", UpgradeTrackBuilder.Build());
            UiFactory.Wire(kit, "_dropPrefab", WeaponPrefabBuilder.BuildPickups());
            var mount = new GameObject("HeavyMount").AddComponent<HeavyMount>();
            mount.transform.SetParent(kit.transform, false);
            UiFactory.Wire(mount, "_catalog", catalog);
            UiFactory.Wire(
                mount,
                "_boltPrefab",
                AssetDatabase.LoadAssetAtPath<GameObject>(BoltPath).GetComponent<PlasmaBolt>()
            );
            UiFactory.Wire(mount, "_grenadePrefab", WeaponPrefabBuilder.BuildGrenade());
            UiFactory.Wire(mount, "_muzzleEffectPrefab", Particle("VFX_MuzzleFlash"));
            UiFactory.Wire(mount, "_hitEffectPrefab", Particle("VFX_PlasmaHit"));
            UiFactory.Wire(mount, "_blastEffectPrefab", Particle("VFX_BarrelExplosion"));
            UiFactory.Wire(kit, "_heavy", mount);
        }

        private static ParticleSystem Particle(string name)
        {
            return AssetDatabase
                .LoadAssetAtPath<GameObject>(FxFolder + name + ".prefab")
                .GetComponent<ParticleSystem>();
        }
    }
}

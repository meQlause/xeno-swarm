using ALS.Combat;
using ALS.Map;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class HazardPrefabs
    {
        [MenuItem("ALS/Story/Build Hazards")]
        public static void Build()
        {
            HazardAssets.EnsureFolders();
            Shootable<FallingRock>(
                new HazardSpec("FallingRock", Color.gray, PrimitiveType.Cube, new HazardTuning(25, 2.5f, 60, 0f))
            );
            Shootable<GlassCrystal>(
                new HazardSpec("GlassCrystal", Color.cyan, PrimitiveType.Capsule, new HazardTuning(15, 5f, 12, 0f))
            );
            Shootable<CryoCanister>(
                new HazardSpec("CryoCanister", Color.blue, PrimitiveType.Capsule, new HazardTuning(20, 5f, 0, 4f))
            );
            Shootable<Capacitor>(
                new HazardSpec("Capacitor", Color.yellow, PrimitiveType.Cylinder, new HazardTuning(30, 3f, 30, 0f))
            );
            Shootable<HealingFruit>(
                new HazardSpec("HealingFruit", Color.green, PrimitiveType.Sphere, new HazardTuning(10, 1f, 0, 0f))
            );
            HazardZones.BuildAll();
            HazardExtras.BuildAll();
            AssetDatabase.SaveAssets();
        }

        public static void Shootable<TBehaviour>(HazardSpec spec)
            where TBehaviour : ShootableHazard
        {
            HazardAssets.Save(Assemble<TBehaviour>(spec), spec.Name);
        }

        public static GameObject Assemble<TBehaviour>(HazardSpec spec)
            where TBehaviour : ShootableHazard
        {
            var root = new GameObject(spec.Name);
            var model = HazardAssets.Primitive("Model", root.transform, spec.Shape, spec.Color);
            var body = model.GetComponent<Collider>();
            var center = new GameObject("Center").transform;
            center.SetParent(root.transform, false);
            center.localPosition = Vector3.up * 0.5f;
            var health = root.AddComponent<HealthComponent>();
            var behaviour = root.AddComponent<TBehaviour>();
            UiFactory.Wire(behaviour, "_data", HazardAssets.Data(spec.Name, spec.Tuning));
            UiFactory.Wire(behaviour, "_health", health);
            UiFactory.Wire(behaviour, "_body", body);
            UiFactory.Wire(behaviour, "_center", center);
            UiFactory.Wire(behaviour, "_model", model);
            return root;
        }
    }
}

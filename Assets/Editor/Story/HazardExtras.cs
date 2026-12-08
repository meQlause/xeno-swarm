using ALS.Combat;
using ALS.Game;
using ALS.Map;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class HazardExtras
    {
        private const string BreakableSource = "Breakable_Crate.asset";

        public static void BuildAll()
        {
            BuildSpan();
            BuildPad();
            BuildRootBarrier();
        }

        private static void BuildSpan()
        {
            var root = new GameObject("FragileBoardwalk");
            var intact = HazardAssets.Primitive(
                "Intact",
                root.transform,
                PrimitiveType.Cube,
                new Color(0.5f, 0.35f, 0.2f)
            );
            intact.transform.localScale = new Vector3(3f, 0.2f, 1.5f);
            var fallen = HazardAssets.Primitive(
                "Fallen",
                root.transform,
                PrimitiveType.Cube,
                new Color(0.3f, 0.2f, 0.1f)
            );
            fallen.transform.localScale = new Vector3(3f, 0.2f, 1.5f);
            fallen.transform.localPosition = Vector3.down * 2f;
            fallen.SetActive(false);
            var span = root.AddComponent<FragileSpan>();
            var data = HazardAssets.Data("FragileBoardwalk", new HazardTuning(40, 1f, 0, 3f));
            UiFactory.Wire(span, "_data", data);
            UiFactory.Wire(span, "_health", root.AddComponent<HealthComponent>());
            UiFactory.Wire(span, "_walkable", intact.GetComponent<Collider>());
            UiFactory.Wire(span, "_intact", intact);
            UiFactory.Wire(span, "_fallen", fallen);
            HazardAssets.Save(root, "FragileBoardwalk");
        }

        private static void BuildPad()
        {
            var root = new GameObject("BounceMushroom");
            var cap = HazardAssets.Primitive(
                "Model",
                root.transform,
                PrimitiveType.Sphere,
                new Color(0.9f, 0.3f, 0.8f)
            );
            cap.transform.localScale = new Vector3(1.6f, 0.6f, 1.6f);
            Object.DestroyImmediate(cap.GetComponent<Collider>());
            var target = new GameObject("Target").transform;
            target.SetParent(root.transform, false);
            target.localPosition = new Vector3(0f, 0f, 7f);
            var pad = root.AddComponent<BouncePad>();
            UiFactory.Wire(pad, "_data", HazardAssets.Data("BounceMushroom", new HazardTuning(1, 1.2f, 0, 0.7f)));
            UiFactory.Wire(pad, "_target", target);
            HazardAssets.Save(root, "BounceMushroom");
        }

        private static void BuildRootBarrier()
        {
            var data = LootTables.Copy<BreakableData>(BreakableSource, "Breakable_RootBarrier.asset");
            var serialized = new SerializedObject(data);
            serialized.FindProperty("_health").intValue = 120;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var root = new GameObject("HiveRootBarrier");
            var model = HazardAssets.Primitive(
                "Model",
                root.transform,
                PrimitiveType.Cube,
                new Color(0.4f, 0.1f, 0.3f)
            );
            model.transform.localScale = new Vector3(4f, 2.5f, 1f);
            var breakable = root.AddComponent<Breakable>();
            UiFactory.Wire(breakable, "_data", data);
            UiFactory.Wire(breakable, "_health", root.AddComponent<HealthComponent>());
            UiFactory.Wire(breakable, "_body", model.GetComponent<Collider>());
            HazardAssets.Save(root, "HiveRootBarrier");
        }
    }
}

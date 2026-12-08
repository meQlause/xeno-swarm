using ALS.Map;
using UnityEngine;

namespace ALS.Editor
{
    public static class HazardZones
    {
        public static void BuildAll()
        {
            var spore = new Color(0.7f, 0.9f, 0.3f);
            var acid = new Color(0.6f, 1f, 0.2f);
            var glow = new Color(0.4f, 1f, 0.8f);
            Burst("SporePod", spore, new HazardTuning(15, 4f, 0, 6f).Slowed(0.4f));
            Burst("AcidPod", acid, new HazardTuning(15, 3f, 8, 8f));
            Burst("GlowSac", glow, new HazardTuning(20, 12f, 0, 20f));
            var sand = new HazardSpec(
                "Quicksand",
                new Color(0.8f, 0.7f, 0.4f),
                PrimitiveType.Cylinder,
                new HazardTuning(1, 3f, 0, 0f)
            );
            var root = Zone(sand.Name, sand.Color, sand.Tuning.Slowed(0.5f), null);
            HazardAssets.SetFlag(root.GetComponent<ZoneHazard>(), "_startsActive");
            HazardAssets.Save(root, sand.Name);
        }

        private static void Burst(string name, Color color, HazardTuning tuning)
        {
            var spec = new HazardSpec(name, color, PrimitiveType.Sphere, new HazardTuning(tuning.Health, 1f, 0, 0f));
            var root = HazardPrefabs.Assemble<ZoneBurst>(spec);
            var zone = Zone(name + "Zone", color, tuning, root.transform);
            zone.SetActive(false);
            UiFactory.Wire(root.GetComponent<ZoneBurst>(), "_zone", zone.GetComponent<ZoneHazard>());
            HazardAssets.Save(root, name);
        }

        private static GameObject Zone(string name, Color color, HazardTuning tuning, Transform parent)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            var disc = HazardAssets.Primitive("Visual", root.transform, PrimitiveType.Cylinder, color);
            Object.DestroyImmediate(disc.GetComponent<Collider>());
            disc.transform.localScale = new Vector3(tuning.Radius * 2f, 0.03f, tuning.Radius * 2f);
            var zone = root.AddComponent<ZoneHazard>();
            UiFactory.Wire(zone, "_data", HazardAssets.Data(name, tuning));
            return root;
        }
    }
}

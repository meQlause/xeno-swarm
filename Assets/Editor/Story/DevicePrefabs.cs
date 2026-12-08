using ALS.Map;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class DevicePrefabs
    {
        [MenuItem("ALS/Story/Build Devices")]
        public static void Build()
        {
            HazardAssets.EnsureFolders();
            BuildTurret();
            BuildFloodlight();
            BuildAlarm();
            BuildGenerator();
            BuildDoor();
            AssetDatabase.SaveAssets();
        }

        private static void BuildTurret()
        {
            var root = DeviceAssets.Start(
                "RepairableTurret",
                PrimitiveType.Cylinder,
                Color.gray,
                new Vector3(1f, 0.6f, 1f)
            );
            var barrel = HazardAssets.Primitive("Barrel", root.transform, PrimitiveType.Cube, Color.black);
            Object.DestroyImmediate(barrel.GetComponent<Collider>());
            barrel.transform.localScale = new Vector3(0.2f, 0.2f, 1.2f);
            barrel.transform.localPosition = new Vector3(0f, 0.9f, 0.6f);
            var turret = root.AddComponent<Turret>();
            var data = HazardAssets.Data("Turret", new HazardTuning(60, 14f, 8, 45f));
            DeviceAssets.WireCommon(turret, data, root);
            UiFactory.Wire(turret, "_indicator", DeviceAssets.Indicator(root, Color.green));
            HazardAssets.Save(root, "RepairableTurret");
        }

        private static void BuildFloodlight()
        {
            var root = DeviceAssets.Start("Floodlight", PrimitiveType.Cube, Color.gray, new Vector3(0.3f, 3f, 0.3f));
            var beam = HazardAssets.Primitive("Beam", root.transform, PrimitiveType.Cube, new Color(1f, 0.95f, 0.6f));
            Object.DestroyImmediate(beam.GetComponent<Collider>());
            beam.transform.localScale = new Vector3(8f, 0.05f, 25f);
            beam.transform.localPosition = new Vector3(0f, 0.1f, 12.5f);
            var light = root.AddComponent<Floodlight>();
            var data = HazardAssets.Data("Floodlight", new HazardTuning(60, 25f, 0, 0f).Slowed(0.6f));
            DeviceAssets.SetNumber(data, "_coneHalfAngle", 20f);
            DeviceAssets.WireCommon(light, data, root);
            UiFactory.Wire(light, "_beam", beam);
            HazardAssets.Save(root, "Floodlight");
        }

        private static void BuildAlarm()
        {
            var root = DeviceAssets.Start("AlarmPanel", PrimitiveType.Cube, Color.red, new Vector3(1f, 1.5f, 0.3f));
            var panel = root.AddComponent<AlarmPanel>();
            var data = HazardAssets.Data("AlarmPanel", new HazardTuning(60, 40f, 0, 20f));
            DeviceAssets.WireCommon(panel, data, root);
            UiFactory.Wire(panel, "_indicator", DeviceAssets.Indicator(root, Color.red));
            HazardAssets.Save(root, "AlarmPanel");
        }

        private static void BuildGenerator()
        {
            var root = DeviceAssets.Start("Generator", PrimitiveType.Cube, Color.yellow, new Vector3(1.5f, 1.2f, 1f));
            var generator = root.AddComponent<Generator>();
            var data = HazardAssets.Data("Generator", new HazardTuning(60, 1f, 0, 0f));
            DeviceAssets.WireCommon(generator, data, root);
            UiFactory.Wire(generator, "_indicator", DeviceAssets.Indicator(root, Color.green));
            HazardAssets.Save(root, "Generator");
        }

        private static void BuildDoor()
        {
            var root = new GameObject("PoweredDoor");
            var model = HazardAssets.Primitive(
                "Model",
                root.transform,
                PrimitiveType.Cube,
                new Color(0.3f, 0.3f, 0.4f)
            );
            model.transform.localScale = new Vector3(4f, 3f, 0.4f);
            model.transform.localPosition = Vector3.up * 1.5f;
            var door = root.AddComponent<PoweredDoor>();
            UiFactory.Wire(door, "_body", model.GetComponent<Collider>());
            UiFactory.Wire(door, "_model", model);
            HazardAssets.Save(root, "PoweredDoor");
        }
    }
}

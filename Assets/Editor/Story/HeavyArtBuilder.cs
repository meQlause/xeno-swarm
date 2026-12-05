using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class HeavyArtBuilder
    {
        private const string Folder = "Assets/Prefabs/Art";
        private const string PalettePath = "Assets/Materials/Palette/";

        [MenuItem("ALS/Story/Build Heavy Weapon Models")]
        public static void BuildAll()
        {
            BuildRailgun();
            BuildFlamer();
            AssetDatabase.SaveAssets();
        }

        private static void BuildRailgun()
        {
            var root = new GameObject("Railgun");
            Paint(Box(root, new Vector3(0f, 0f, 0f), new Vector3(0.2f, 0.16f, 0.6f)), "Armor_Dark");
            Paint(Box(root, new Vector3(0f, 0f, -0.42f), new Vector3(0.14f, 0.12f, 0.26f)), "Metal_Gun");
            Paint(Box(root, new Vector3(0f, -0.13f, -0.05f), new Vector3(0.07f, 0.2f, 0.09f)), "Armor_Dark");
            Paint(Rod(root, new Vector3(-0.075f, 0.03f, 0.55f), 0.04f, 1f), "Metal_Light");
            Paint(Rod(root, new Vector3(0.075f, 0.03f, 0.55f), 0.04f, 1f), "Metal_Light");
            Paint(Box(root, new Vector3(0f, 0.03f, 0.55f), new Vector3(0.05f, 0.03f, 1f)), "Glow_Cyan");
            Paint(Box(root, new Vector3(0f, 0.03f, 1.05f), new Vector3(0.26f, 0.1f, 0.06f)), "Metal_Light");
            foreach (var coilZ in new[] { 0.35f, 0.55f, 0.75f, 0.95f })
            {
                Paint(Rod(root, new Vector3(0f, 0.03f, coilZ), 0.13f, 0.045f), "Glow_Cyan");
            }

            Save(root);
        }

        private static void BuildFlamer()
        {
            var root = new GameObject("Flamer");
            Paint(Box(root, Vector3.zero, new Vector3(0.18f, 0.15f, 0.45f)), "Armor_Dark");
            Paint(Box(root, new Vector3(0f, -0.12f, -0.12f), new Vector3(0.07f, 0.2f, 0.09f)), "Armor_Dark");
            Paint(Rod(root, new Vector3(0f, 0f, 0.5f), 0.07f, 0.5f), "Metal_Gun");
            Paint(Rod(root, new Vector3(0f, 0f, 0.45f), 0.11f, 0.12f), "Hazard_Yellow");
            Paint(Rod(root, new Vector3(0f, 0f, 0.8f), 0.1f, 0.08f), "Glow_Orange");
            Paint(Rod(root, new Vector3(0f, 0.2f, -0.05f), 0.15f, 0.55f), "Hazard_Yellow");
            Paint(Rod(root, new Vector3(0f, 0.2f, -0.2f), 0.16f, 0.05f), "Armor_Dark");
            Paint(Rod(root, new Vector3(0f, 0.2f, 0.1f), 0.16f, 0.05f), "Armor_Dark");
            Paint(Rod(root, new Vector3(0.11f, 0.02f, 0.6f), 0.012f, 0.5f), "Metal_Light");
            Paint(Sphere(root, new Vector3(0.11f, 0.02f, 0.86f), 0.07f), "Glow_Orange");
            Save(root);
        }

        private static void Save(GameObject root)
        {
            GraphBuilder.SaveTo(root, Folder, root.name);
        }

        private static GameObject Box(GameObject root, Vector3 position, Vector3 size)
        {
            return Part(root, PrimitiveType.Cube, position, size);
        }

        private static GameObject Rod(GameObject root, Vector3 position, float radius, float length)
        {
            var size = new Vector3(radius * 2f, length / 2f, radius * 2f);
            var part = Part(root, PrimitiveType.Cylinder, position, size);
            part.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return part;
        }

        private static GameObject Sphere(GameObject root, Vector3 position, float radius)
        {
            return Part(root, PrimitiveType.Sphere, position, Vector3.one * radius * 2f);
        }

        private static GameObject Part(GameObject root, PrimitiveType type, Vector3 position, Vector3 size)
        {
            var part = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            return part;
        }

        private static void Paint(GameObject part, string material)
        {
            var asset = AssetDatabase.LoadAssetAtPath<Material>(PalettePath + material + ".mat");
            part.GetComponent<MeshRenderer>().sharedMaterial = asset;
        }
    }
}

using ALS.Map;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class HazardAssets
    {
        public const string PrefabFolder = "Assets/Prefabs/Map/Hazards/";
        private const string DataFolder = "Assets/Data/Map/Hazards/";
        private const string MaskSource = "Assets/Data/Map/Loot/FuelBarrel.asset";

        public static void EnsureFolders()
        {
            Ensure("Assets/Data/Map", "Hazards");
            Ensure("Assets/Prefabs", "Map");
            Ensure("Assets/Prefabs/Map", "Hazards");
        }

        public static HazardData Data(string name, HazardTuning tuning)
        {
            var path = DataFolder + name + ".asset";
            var data = AssetDatabase.LoadAssetAtPath<HazardData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<HazardData>();
                AssetDatabase.CreateAsset(data, path);
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("_health").intValue = tuning.Health;
            serialized.FindProperty("_radius").floatValue = tuning.Radius;
            serialized.FindProperty("_damage").intValue = tuning.Damage;
            serialized.FindProperty("_seconds").floatValue = tuning.Seconds;
            serialized.FindProperty("_slowScale").floatValue = tuning.SlowScale;
            serialized.FindProperty("_enemyMask.m_Bits").intValue = EnemyMask();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return data;
        }

        public static void SetFlag(Object target, string field)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static GameObject Save(GameObject root, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + name + ".prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        public static GameObject Primitive(string name, Transform parent, PrimitiveType shape, Color color)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.GetComponent<Renderer>().sharedMaterial = GlowArt.Emissive(
                "Hazard_" + ColorUtility.ToHtmlStringRGB(color),
                color
            );
            return part;
        }

        private static int EnemyMask()
        {
            var source = new SerializedObject(AssetDatabase.LoadAssetAtPath<PropData>(MaskSource));
            return source.FindProperty("_enemyMask.m_Bits").intValue;
        }

        private static void Ensure(string parent, string folder)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + folder))
            {
                AssetDatabase.CreateFolder(parent, folder);
            }
        }
    }
}

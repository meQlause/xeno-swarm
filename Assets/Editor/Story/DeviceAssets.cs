using ALS.Combat;
using ALS.Map;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class DeviceAssets
    {
        public static GameObject Start(string name, PrimitiveType shape, Color color, Vector3 scale)
        {
            var root = new GameObject(name);
            root.AddComponent<HealthComponent>();
            var model = HazardAssets.Primitive("Model", root.transform, shape, color);
            model.transform.localScale = scale;
            model.transform.localPosition = Vector3.up * scale.y * 0.5f;
            return root;
        }

        public static GameObject Indicator(GameObject root, Color color)
        {
            var lamp = HazardAssets.Primitive("Indicator", root.transform, PrimitiveType.Sphere, color);
            Object.DestroyImmediate(lamp.GetComponent<Collider>());
            lamp.transform.localScale = Vector3.one * 0.4f;
            lamp.transform.localPosition = Vector3.up * 2f;
            lamp.SetActive(false);
            return lamp;
        }

        public static void WireCommon(Object behaviour, HazardData data, GameObject root)
        {
            UiFactory.Wire(behaviour, "_data", data);
            UiFactory.Wire(behaviour, "_health", root.GetComponent<HealthComponent>());
        }

        public static void SetNumber(Object target, string field, float value)
        {
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(field);
            if (property.propertyType == SerializedPropertyType.Integer)
            {
                property.intValue = (int)value;
            }
            else
            {
                property.floatValue = value;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

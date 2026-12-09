using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignSerialized
    {
        internal static void Reference(SerializedObject owner, string name, Object value)
        {
            owner.FindProperty(name).objectReferenceValue = value;
        }

        internal static void Text(SerializedObject owner, string name, string value)
        {
            owner.FindProperty(name).stringValue = value;
        }

        internal static void Texts(SerializedObject owner, string name, IReadOnlyList<string> values)
        {
            var property = owner.FindProperty(name);
            property.arraySize = values.Count;
            for (var index = 0; index < property.arraySize; index++)
            {
                property.GetArrayElementAtIndex(index).stringValue = values[index];
            }
        }

        internal static void Floats(SerializedObject owner, string name, IReadOnlyList<float> values)
        {
            var property = owner.FindProperty(name);
            property.arraySize = values?.Count ?? 0;
            for (var index = 0; index < property.arraySize; index++)
            {
                property.GetArrayElementAtIndex(index).floatValue = values[index];
            }
        }

        internal static void References<TAsset>(SerializedObject owner, string name, IReadOnlyList<TAsset> values)
            where TAsset : Object
        {
            var property = owner.FindProperty(name);
            property.arraySize = values.Count;
            for (var index = 0; index < values.Count; index++)
            {
                property.GetArrayElementAtIndex(index).objectReferenceValue = values[index];
            }
        }

        internal static TAsset LoadOrCreate<TAsset>(string path)
            where TAsset : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }
}

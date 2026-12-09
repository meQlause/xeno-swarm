using System.IO;
using ALS.Weapons;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class WeaponDataBuilder
    {
        private const string Folder = "Assets/Data/Weapons";
        private const string HeavyFolder = Folder + "/Heavy";

        public static WeaponCatalog Build()
        {
            Directory.CreateDirectory(HeavyFolder);
            var blaster = AssetDatabase.LoadAssetAtPath<WeaponData>(Folder + "/PlasmaBlaster.asset");
            var specs = HeavySpecsExtra.Combined();
            var heavies = new Object[specs.Length];
            for (var index = 0; index < heavies.Length; index++)
            {
                var spec = specs[index];
                var bolt = Ensure(HeavyFolder + "/Bolt" + spec.WeaponId + ".asset", () => Object.Instantiate(blaster));
                Apply(bolt, spec.Bolt);
                heavies[index] = BuildHeavy(spec, bolt);
            }

            var catalog = Ensure(Folder + "/WeaponCatalog.asset", ScriptableObject.CreateInstance<WeaponCatalog>);
            UiFactory.WireAll(catalog, "_heavies", heavies);
            ApplyPistolSignature(catalog);
            return catalog;
        }

        public static TAsset Ensure<TAsset>(string path, System.Func<TAsset> create)
            where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
            {
                asset = create();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        public static void Apply(Object target, (string Path, float Value)[] values)
        {
            var serialized = new SerializedObject(target);
            foreach (var (path, value) in values)
            {
                Set(serialized.FindProperty(path), value);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static HeavyWeaponData BuildHeavy(HeavySpec spec, WeaponData bolt)
        {
            var path = HeavyFolder + "/" + spec.WeaponId + ".asset";
            var heavy = Ensure(path, ScriptableObject.CreateInstance<HeavyWeaponData>);
            Apply(heavy, spec.Weapon);
            var serialized = new SerializedObject(heavy);
            serialized.FindProperty("_id").stringValue = spec.WeaponId;
            serialized.FindProperty("_title").stringValue = spec.Title;
            serialized.FindProperty("_style").enumValueIndex = (int)spec.Style;
            serialized.FindProperty("_category").enumValueIndex = (int)spec.Category;
            serialized.FindProperty("_bolt").objectReferenceValue = bolt;
            WriteSignature(
                serialized.FindProperty("_signature"),
                spec.Signature,
                spec.SignatureTitle,
                spec.SignatureText
            );
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return heavy;
        }

        private static void ApplyPistolSignature(WeaponCatalog catalog)
        {
            var serialized = new SerializedObject(catalog);
            WriteSignature(
                serialized.FindProperty("_pistolSignature"),
                SignatureMod.ChargedShot,
                "Charged Shot",
                "Hold fire to charge one heavy, piercing plasma shot. Designed, not built yet."
            );
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WriteSignature(SerializedProperty signature, SignatureMod mod, string title, string text)
        {
            signature.FindPropertyRelative("_mod").enumValueIndex = (int)mod;
            signature.FindPropertyRelative("_title").stringValue = title;
            signature.FindPropertyRelative("_description").stringValue = text;
        }

        private static void Set(SerializedProperty property, float value)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    property.intValue = Mathf.RoundToInt(value);
                    break;
                case SerializedPropertyType.Boolean:
                    property.boolValue = value > 0f;
                    break;
                default:
                    property.floatValue = value;
                    break;
            }
        }
    }
}

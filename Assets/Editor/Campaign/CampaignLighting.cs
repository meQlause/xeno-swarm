using ALS.Atmosphere;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignLighting
    {
        private const string Template = "Assets/Data/Atmosphere/Ch1_Dusk.asset";

        internal static void Configure(CampaignSceneData plan, LightingProfileApplier applier)
        {
            var path = $"{plan.DataFolder}/Lighting.asset";
            var profile = AssetDatabase.LoadAssetAtPath<LightingProfile>(path);
            if (profile == null)
            {
                AssetDatabase.CopyAsset(Template, path);
                profile = AssetDatabase.LoadAssetAtPath<LightingProfile>(path);
            }

            var tint = ColorFor(plan.Index);
            using var values = new SerializedObject(profile);
            values.FindProperty("_fog._color").colorValue = tint;
            values.FindProperty("_ambient._sky").colorValue = Color.Lerp(tint, Color.white, 0.37f);
            values.FindProperty("_ambient._equator").colorValue = Color.Lerp(tint, Color.white, 0.25f);
            values.FindProperty("_sun._color").colorValue = Color.Lerp(tint, Color.white, 0.57f);
            values.ApplyModifiedPropertiesWithoutUndo();
            using var target = new SerializedObject(applier);
            CampaignSerialized.Reference(target, "_profile", profile);
            target.ApplyModifiedPropertiesWithoutUndo();
            applier.Apply(profile);
        }

        private static Color ColorFor(int chapter)
        {
            return chapter switch
            {
                2 => new Color(0.33f, 0.18f, 0.26f),
                3 => new Color(0.12f, 0.23f, 0.14f),
                4 => new Color(0.2f, 0.24f, 0.41f),
                5 => new Color(0.13f, 0.21f, 0.17f),
                6 => new Color(0.13f, 0.22f, 0.39f),
                7 => new Color(0.12f, 0.24f, 0.28f),
                _ => new Color(0.31f, 0.11f, 0.16f),
            };
        }
    }
}

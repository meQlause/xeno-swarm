using ALS.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Editor.Campaign
{
    internal static class CampaignWaterArt
    {
        internal static void Create(Transform root, CampaignSceneData plan, CampaignFeature feature)
        {
            root.position += Vector3.up * feature.Size.y;
            root.gameObject.layer = LayerMask.NameToLayer("Water");
            var ellipse = feature.Kind == "water_ellipse";
            var visual = GameObject.CreatePrimitive(ellipse ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            visual.name = "Water Surface";
            visual.transform.SetParent(root, false);
            visual.transform.localScale = new Vector3(feature.Size.x, 0.025f, feature.Size.z);
            visual.GetComponent<Renderer>().sharedMaterial = WaterMaterial(plan);
            Object.DestroyImmediate(visual.GetComponent<Collider>());

            var water = root.gameObject.AddComponent<ChapterWater>();
            using var values = new SerializedObject(water);
            values.FindProperty("_halfSize").vector2Value = new Vector2(feature.Size.x, feature.Size.z) * 0.5f;
            values.FindProperty("_isEllipse").boolValue = ellipse;
            values.FindProperty("_speed").floatValue = feature.Speed;
            values.FindProperty("_damagePerSecond").intValue = feature.Damage;
            values.ApplyModifiedPropertiesWithoutUndo();

            var collider = root.gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(feature.Size.x, 1f, feature.Size.z);
        }

        private static Material WaterMaterial(CampaignSceneData plan)
        {
            var tint = plan.Index == 3 ? new Color(0.16f, 0.32f, 0.21f, 0.58f) : new Color(0.1f, 0.39f, 0.44f, 0.57f);
            var material = CampaignStructures.Solid(plan, "Water", tint);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            return material;
        }
    }
}

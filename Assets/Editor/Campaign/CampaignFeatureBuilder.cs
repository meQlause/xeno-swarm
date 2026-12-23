using ALS.Game;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignFeatureBuilder
    {
        internal static void Create(Transform map, Terrain terrain, CampaignSceneData plan)
        {
            var parent = new GameObject("Chapter Mechanics").transform;
            parent.SetParent(map, false);
            foreach (var feature in plan.Features)
            {
                Build(parent, terrain, plan, feature);
            }
        }

        private static void Build(Transform parent, Terrain terrain, CampaignSceneData plan, CampaignFeature feature)
        {
            var root = FeatureRoot(parent, terrain, feature);
            switch (feature.Kind)
            {
                case "water_box":
                case "water_ellipse":
                    CampaignWaterArt.Create(root, plan, feature);
                    break;
                case "bridge":
                    var spans = CampaignStructures.Bridge(root, terrain, plan, feature);
                    if (feature.Requires.Length > 0)
                    {
                        Device(root, feature, null, spans);
                    }

                    break;
                case "gate":
                    Device(root, feature, CampaignStructures.Gate(root, plan, feature), null);
                    break;
                case "chase_start":
                    Pursuit(root, terrain, feature);
                    Device(root, feature, null, null);
                    break;
                default:
                    SetDevice(root, feature, plan);
                    break;
            }
        }

        private static Transform FeatureRoot(Transform parent, Terrain terrain, CampaignFeature feature)
        {
            var root = new GameObject(feature.Key).transform;
            root.SetParent(parent, false);
            root.SetPositionAndRotation(
                CampaignTerrain.Ground(terrain, feature.Position),
                Quaternion.Euler(0f, feature.Yaw, 0f)
            );
            return root;
        }

        private static void SetDevice(Transform root, CampaignFeature feature, CampaignSceneData plan)
        {
            var kind = feature.Kind;
            var art = CampaignStructures.Model(root, feature.Asset);
            if (art == null && kind is "pickup" or "target" or "device")
            {
                art = CampaignStructures.Marker(root, plan);
            }

            var hide = kind is "pickup" or "target" ? art : null;
            var show = kind == "reveal" ? art : null;
            if (kind == "target")
            {
                root.gameObject.layer = LayerMask.NameToLayer("Props");
                var collider = root.gameObject.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 0.8f, 0f);
                collider.size = new Vector3(1.8f, 2f, 1.8f);
            }

            Device(root, feature, hide, show);
        }

        private static void Device(Transform root, CampaignFeature feature, GameObject hide, GameObject show)
        {
            var device = root.gameObject.AddComponent<ChapterDevice>();
            using var serialized = new SerializedObject(device);
            CampaignSerialized.Text(serialized, "_key", feature.Key);
            CampaignSerialized.Text(serialized, "_prompt", feature.Prompt);
            CampaignSerialized.Text(serialized, "_message", feature.Message);
            CampaignSerialized.Texts(serialized, "_requires", feature.Requires);
            var proximity = feature.Kind switch
            {
                "reveal" => 92f,
                "chase_start" or "chase_finish" => 24f,
                "gate" or "bridge" => 14f,
                _ => 5f,
            };
            serialized.FindProperty("_reach").floatValue = proximity;
            serialized.FindProperty("_needsShot").boolValue = feature.Kind == "target";
            CampaignSerialized.Reference(serialized, "_hideOnActivation", hide);
            CampaignSerialized.Reference(serialized, "_showOnActivation", show);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Pursuit(Transform root, Terrain terrain, CampaignFeature feature)
        {
            var model = CampaignStructures.Model(root, feature.Asset);
            if (model == null)
            {
                return;
            }

            model.transform.position = CampaignTerrain.Ground(terrain, feature.Trail[0]);
            var pursuit = root.gameObject.AddComponent<ChapterPursuit>();
            using var serialized = new SerializedObject(pursuit);
            CampaignSerialized.Reference(serialized, "_hunter", model.transform);
            CampaignSerialized.Text(serialized, "_begin", feature.Key);
            CampaignSerialized.Text(serialized, "_finish", "ChaseFinish");
            CampaignSerialized.Reference(
                serialized,
                "_warning",
                AssetDatabase.LoadAssetAtPath<Material>("Assets/VFX/Materials/BossWarning.mat")
            );
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

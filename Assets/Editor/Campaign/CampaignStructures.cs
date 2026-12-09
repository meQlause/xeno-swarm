using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignStructures
    {
        internal static GameObject Model(Transform parent, string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            return asset != null ? (GameObject)PrefabUtility.InstantiatePrefab(asset, parent) : null;
        }

        internal static GameObject Marker(Transform parent, CampaignSceneData plan)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = Vector3.up;
            marker.transform.localScale = Vector3.one * 0.85f;
            Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.GetComponent<Renderer>().sharedMaterial = Solid(
                plan,
                "Objective Marker",
                new Color(0.05f, 0.8f, 0.7f)
            );
            return marker;
        }

        internal static GameObject Gate(Transform root, CampaignSceneData plan, CampaignFeature feature)
        {
            var barrier = new GameObject("Barrier");
            barrier.transform.SetParent(root, false);
            barrier.layer = LayerMask.NameToLayer("Props");
            var collider = barrier.AddComponent<BoxCollider>();
            collider.center = Vector3.up * (feature.Size.y * 0.5f);
            collider.size = feature.Size;
            if (Model(barrier.transform, feature.Asset) == null)
            {
                var finish = Solid(plan, "Door Surface", new Color(0.23f, 0.38f, 0.3f));
                var visual = Cube(barrier.transform, feature.Size, finish);
                visual.transform.localPosition = collider.center;
                Object.DestroyImmediate(visual.GetComponent<Collider>());
            }

            return barrier;
        }

        internal static GameObject Bridge(
            Transform root,
            Terrain terrain,
            CampaignSceneData plan,
            CampaignFeature feature
        )
        {
            var group = new GameObject("Deck");
            group.transform.SetParent(root, false);
            var material = Solid(
                plan,
                "Bridge Deck",
                plan.Index == 3 ? new Color(0.27f, 0.17f, 0.095f) : new Color(0.24f, 0.29f, 0.32f)
            );
            var points = feature.Trail;
            for (var index = 1; index < points.Length; index++)
            {
                var first = CampaignTerrain.Ground(terrain, points[index - 1], feature.Size.y);
                var last = CampaignTerrain.Ground(terrain, points[index], feature.Size.y);
                var heading = last - first;
                var scale = new Vector3(feature.Size.x, 0.48f, heading.magnitude + 0.6f);
                var span = Cube(group.transform, scale, material);
                span.layer = LayerMask.NameToLayer("Ground");
                span.transform.SetPositionAndRotation((first + last) * 0.5f, Quaternion.LookRotation(heading));
            }

            return group;
        }

        internal static Material Solid(CampaignSceneData plan, string assetName, Color color)
        {
            var path = $"{plan.DataFolder}/{assetName}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject Cube(Transform parent, Vector3 scale, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.SetParent(parent, false);
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }
    }
}

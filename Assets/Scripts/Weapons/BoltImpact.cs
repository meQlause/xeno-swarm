using UnityEngine;

namespace ALS.Weapons
{
    public static class BoltImpact
    {
        public static Vector3 Resolve(Collider collider, Vector3 cameraPosition, Vector3 tip, Vector3 fallback)
        {
            var ray = new Ray(cameraPosition, tip - cameraPosition);
            if (collider.Raycast(ray, out var surface, Mathf.Infinity))
            {
                return surface.point;
            }

            return collider is MeshCollider { convex: false } ? fallback : collider.ClosestPoint(tip);
        }
    }
}

using ALS.Enemies;
using UnityEngine;

namespace ALS.Game
{
    public static class PursuitMarker
    {
        private const float FullTurn = 360f;

        public static Transform Create(Transform parent, float radius, Material warning)
        {
            var marker = new GameObject("LungeMarker");
            marker.transform.SetParent(parent, false);
            marker.transform.localScale = new Vector3(radius, 1f, radius);
            marker.AddComponent<MeshFilter>().sharedMesh = GroundShapes.Sector(FullTurn);
            marker.AddComponent<MeshRenderer>().sharedMaterial = warning;
            marker.SetActive(false);
            return marker.transform;
        }
    }
}

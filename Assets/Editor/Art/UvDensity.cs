using UnityEngine;

namespace ALS.Editor.Art
{
    public static class UvDensity
    {
        private const float MinimumUvArea = 1e-8f;

        public static float MetersPerUv(UvSurface surface)
        {
            var worldArea = 0f;
            var uvArea = 0f;
            var triangles = surface.Triangles;
            for (var index = 0; index + 2 < triangles.Length; index += 3)
            {
                var first = triangles[index];
                var second = triangles[index + 1];
                var third = triangles[index + 2];
                worldArea += WorldArea(surface, first, second, third);
                uvArea += UvArea(surface.Uvs[first], surface.Uvs[second], surface.Uvs[third]);
            }

            return uvArea < MinimumUvArea ? 0f : Mathf.Sqrt(worldArea / uvArea);
        }

        public static void ScaleUvs(Vector2[] uvs, float factor)
        {
            for (var index = 0; index < uvs.Length; index++)
            {
                uvs[index] *= factor;
            }
        }

        private static float WorldArea(UvSurface surface, int first, int second, int third)
        {
            var origin = Vector3.Scale(surface.Vertices[first], surface.Scale);
            var edgeA = Vector3.Scale(surface.Vertices[second], surface.Scale) - origin;
            var edgeB = Vector3.Scale(surface.Vertices[third], surface.Scale) - origin;
            return Vector3.Cross(edgeA, edgeB).magnitude * 0.5f;
        }

        private static float UvArea(Vector2 first, Vector2 second, Vector2 third)
        {
            var edgeA = second - first;
            var edgeB = third - first;
            return Mathf.Abs((edgeA.x * edgeB.y) - (edgeA.y * edgeB.x)) * 0.5f;
        }
    }
}

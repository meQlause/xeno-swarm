using UnityEngine;

namespace ALS.Enemies
{
    public static class GroundShapes
    {
        private const int DegreesPerStep = 10;

        public static Mesh Sector(float degrees, float innerRadius)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(degrees / DegreesPerStep));
            var vertices = new Vector3[(steps + 1) * 2];
            var triangles = new int[steps * 6];
            for (var step = 0; step <= steps; step++)
            {
                var angle = ((degrees * step / steps) - (degrees * 0.5f)) * Mathf.Deg2Rad;
                var rim = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                vertices[step * 2] = rim * innerRadius;
                vertices[(step * 2) + 1] = rim;
                if (step < steps)
                {
                    FillQuad(triangles, step);
                }
            }

            var sector = new Mesh { vertices = vertices, triangles = triangles };
            sector.RecalculateBounds();
            return sector;
        }

        internal static Mesh Lane()
        {
            var lane = new Mesh
            {
                vertices = new[]
                {
                    new Vector3(-0.5f, 0f, 0f),
                    new Vector3(-0.5f, 0f, 1f),
                    new Vector3(0.5f, 0f, 1f),
                    new Vector3(0.5f, 0f, 0f),
                },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
            lane.RecalculateBounds();
            return lane;
        }

        private static void FillQuad(int[] triangles, int step)
        {
            var first = step * 6;
            var corner = step * 2;
            triangles[first] = corner;
            triangles[first + 1] = corner + 1;
            triangles[first + 2] = corner + 3;
            triangles[first + 3] = corner;
            triangles[first + 4] = corner + 3;
            triangles[first + 5] = corner + 2;
        }
    }
}

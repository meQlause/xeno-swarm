using UnityEngine;

namespace ALS.Enemies
{
    public static class GroundShapes
    {
        private const int DegreesPerStep = 10;
        private const float FullTurn = 360f;
        private const float HalfRing = 0.5f;
        private const int RingTiles = 12;

        public static Mesh Sector(float degrees)
        {
            var steps = StepsFor(degrees);
            var vertices = new Vector3[(steps + 1) * 2];
            var tiles = new Vector2[vertices.Length];
            for (var step = 0; step <= steps; step++)
            {
                var share = step / (float)steps;
                var rim = RimAt((share - 0.5f) * degrees);
                vertices[(step * 2) + 1] = rim;
                tiles[step * 2] = degrees < FullTurn ? new Vector2(share, 0f) : Vector2.one * 0.5f;
                tiles[(step * 2) + 1] = degrees < FullTurn ? new Vector2(share, 1f) : OnDisc(rim);
            }

            return Build(vertices, tiles, steps);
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
                uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
            lane.RecalculateBounds();
            return lane;
        }

        internal static Mesh Ring(Vector3[] vertices)
        {
            var steps = StepsFor(FullTurn);
            var tiles = new Vector2[vertices.Length];
            for (var step = 0; step <= steps; step++)
            {
                var along = RingTiles * step / (float)steps;
                tiles[step * 2] = new Vector2(0f, along);
                tiles[(step * 2) + 1] = new Vector2(1f, along);
            }

            return Build(vertices, tiles, steps);
        }

        internal static Vector3[] RingVertices() => new Vector3[(StepsFor(FullTurn) + 1) * 2];

        internal static void FillRing(Vector3[] vertices, float reach, float width)
        {
            var inner = Mathf.Max(0f, reach - (width * HalfRing));
            var outer = reach + (width * HalfRing);
            var last = (vertices.Length / 2) - 1;
            for (var step = 0; step <= last; step++)
            {
                var rim = RimAt(FullTurn * step / last);
                vertices[step * 2] = rim * inner;
                vertices[(step * 2) + 1] = rim * outer;
            }
        }

        private static int StepsFor(float degrees) => Mathf.Max(1, Mathf.CeilToInt(degrees / DegreesPerStep));

        private static Vector2 OnDisc(Vector3 rim) => new Vector2((rim.x + 1f) * 0.5f, (rim.z + 1f) * 0.5f);

        private static Vector3 RimAt(float degrees)
        {
            var angle = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
        }

        private static Mesh Build(Vector3[] vertices, Vector2[] tiles, int steps)
        {
            var triangles = new int[steps * 6];
            for (var step = 0; step < steps; step++)
            {
                FillQuad(triangles, step);
            }

            var shape = new Mesh
            {
                vertices = vertices,
                uv = tiles,
                triangles = triangles,
            };
            shape.RecalculateBounds();
            return shape;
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

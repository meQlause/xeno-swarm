using UnityEngine;

namespace ALS.Feedback
{
    public static class AmbientScatterRules
    {
        public const int MinCount = 6;
        public const int MaxCount = 14;

        private const int CountSpan = MaxCount - MinCount + 1;
        private const float CellJitterMin = 0.12f;
        private const float CellJitterSpan = 0.76f;
        private const float DriftBias = 0.35f;

        private static readonly AmbientKind[] _hazardKinds =
        {
            AmbientKind.SmokeColumn,
            AmbientKind.FlickeringFire,
            AmbientKind.SteamVent,
            AmbientKind.SparkingCable,
            AmbientKind.DrippingWater,
        };

        public static int CountForSeed(int seed)
        {
            return MinCount + ((seed & int.MaxValue) % CountSpan);
        }

        public static AmbientPlacement[] Scatter(Rect area, float height, int seed, AmbientKind biomeDrift)
        {
            var center = new Vector3(area.center.x, height, area.center.y);
            var size = new Vector3(area.width, 0f, area.height);
            return Scatter(new Bounds(center, size), seed, biomeDrift);
        }

        public static AmbientPlacement[] Scatter(Bounds area, int seed, AmbientKind biomeDrift)
        {
            var random = new System.Random(seed);
            var count = CountForSeed(seed);
            var columns = Mathf.CeilToInt(Mathf.Sqrt(count));
            var rows = Mathf.CeilToInt((float)count / columns);
            var cells = ShuffledCells(columns * rows, random);
            var placements = new AmbientPlacement[count];
            for (var index = 0; index < count; index++)
            {
                var cell = cells[index];
                var col = cell % columns;
                var row = cell / columns;
                var pos = CellPosition(area, new Vector2Int(col, row), new Vector2Int(columns, rows), random);
                var kind = PickKind(random, biomeDrift);
                placements[index] = new AmbientPlacement(pos, kind, random.Next());
            }

            return placements;
        }

        private static int[] ShuffledCells(int total, System.Random random)
        {
            var cells = new int[total];
            for (var index = 0; index < total; index++)
            {
                cells[index] = index;
            }

            for (var index = total - 1; index > 0; index--)
            {
                var swap = random.Next(index + 1);
                (cells[index], cells[swap]) = (cells[swap], cells[index]);
            }

            return cells;
        }

        private static Vector3 CellPosition(Bounds area, Vector2Int cell, Vector2Int grid, System.Random random)
        {
            var cellWidth = area.size.x / Mathf.Max(1, grid.x);
            var cellDepth = area.size.z / Mathf.Max(1, grid.y);
            var offsetX = CellJitterMin + ((float)random.NextDouble() * CellJitterSpan);
            var offsetZ = CellJitterMin + ((float)random.NextDouble() * CellJitterSpan);
            var posX = Mathf.Clamp(area.min.x + ((cell.x + offsetX) * cellWidth), area.min.x, area.max.x);
            var posZ = Mathf.Clamp(area.min.z + ((cell.y + offsetZ) * cellDepth), area.min.z, area.max.z);
            return new Vector3(posX, area.center.y, posZ);
        }

        private static AmbientKind PickKind(System.Random random, AmbientKind biomeDrift)
        {
            if (random.NextDouble() < DriftBias)
            {
                return biomeDrift;
            }

            return _hazardKinds[random.Next(_hazardKinds.Length)];
        }
    }
}

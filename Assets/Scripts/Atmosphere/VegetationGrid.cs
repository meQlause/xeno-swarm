using UnityEngine;

namespace ALS.Atmosphere
{
    public sealed class VegetationGrid
    {
        private readonly Vector2 _origin;

        public VegetationGrid(Vector2 origin, float cellSize, int width, int depth)
        {
            _origin = origin;
            CellSize = cellSize;
            Width = width;
            Depth = depth;
        }

        public float CellSize { get; }

        public int Width { get; }

        public int Depth { get; }

        public int CellCount => Width * Depth;

        public int CellIndex(float worldX, float worldZ)
        {
            var column = Mathf.FloorToInt((worldX - _origin.x) / CellSize);
            var row = Mathf.FloorToInt((worldZ - _origin.y) / CellSize);
            return column < 0 || row < 0 || column >= Width || row >= Depth ? -1 : (row * Width) + column;
        }

        public Vector2 CellMin(int cell)
        {
            return _origin + (new Vector2(cell % Width, cell / Width) * CellSize);
        }

        public int CollectCells(Vector2 centre, float radius, int[] result)
        {
            var first = ClampedCell(centre - (Vector2.one * radius));
            var last = ClampedCell(centre + (Vector2.one * radius));
            var count = 0;
            for (var row = first.y; row <= last.y; row++)
            {
                for (var column = first.x; column <= last.x && count < result.Length; column++)
                {
                    var cell = (row * Width) + column;
                    if (DistanceSquaredToCell(cell, centre) <= radius * radius)
                    {
                        result[count++] = cell;
                    }
                }
            }

            return count;
        }

        private Vector2Int ClampedCell(Vector2 point)
        {
            var column = Mathf.Clamp(Mathf.FloorToInt((point.x - _origin.x) / CellSize), 0, Width - 1);
            var row = Mathf.Clamp(Mathf.FloorToInt((point.y - _origin.y) / CellSize), 0, Depth - 1);
            return new Vector2Int(column, row);
        }

        private float DistanceSquaredToCell(int cell, Vector2 point)
        {
            var min = CellMin(cell);
            var nearestX = Mathf.Clamp(point.x, min.x, min.x + CellSize);
            var nearestZ = Mathf.Clamp(point.y, min.y, min.y + CellSize);
            return ((point.x - nearestX) * (point.x - nearestX)) + ((point.y - nearestZ) * (point.y - nearestZ));
        }
    }
}

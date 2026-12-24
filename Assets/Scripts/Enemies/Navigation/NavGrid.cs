using UnityEngine;

namespace ALS.Navigation
{
    public class NavGrid
    {
        private readonly bool[] _blocked;
        private readonly float[] _ground;
        private float _originX;
        private float _originZ;

        public NavGrid(Vector3 origin, float cellSize, int width, int height)
        {
            _originX = origin.x;
            _originZ = origin.z;
            CellSize = cellSize;
            Width = width;
            Height = height;
            _blocked = new bool[width * height];
            _ground = new float[width * height];
        }

        public float CellSize { get; }

        public int Width { get; }

        public int Height { get; }

        public int Count => _blocked.Length;

        public void Recentre(Vector3 center)
        {
            _originX = center.x - (Width * CellSize * 0.5f);
            _originZ = center.z - (Height * CellSize * 0.5f);
        }

        public int CellX(int cell)
        {
            return cell % Width;
        }

        public int CellZ(int cell)
        {
            return cell / Width;
        }

        public int ToCell(Vector3 world)
        {
            var cellX = Mathf.Clamp(Mathf.FloorToInt((world.x - _originX) / CellSize), 0, Width - 1);
            var cellZ = Mathf.Clamp(Mathf.FloorToInt((world.z - _originZ) / CellSize), 0, Height - 1);
            return (cellZ * Width) + cellX;
        }

        public Vector3 CellCenter(int cell)
        {
            return new Vector3(
                _originX + ((CellX(cell) + 0.5f) * CellSize),
                0f,
                _originZ + ((CellZ(cell) + 0.5f) * CellSize)
            );
        }

        public void SetGround(int cell, float height)
        {
            _ground[cell] = height;
        }

        public float GroundHeight(Vector3 world)
        {
            var gridX = ((world.x - _originX) / CellSize) - 0.5f;
            var gridZ = ((world.z - _originZ) / CellSize) - 0.5f;
            var cellX = Mathf.Clamp(Mathf.FloorToInt(gridX), 0, Width - 2);
            var cellZ = Mathf.Clamp(Mathf.FloorToInt(gridZ), 0, Height - 2);
            var first = (cellZ * Width) + cellX;
            var second = first + Width;
            var fracX = Mathf.Clamp01(gridX - cellX);
            var near = Mathf.Lerp(_ground[first], _ground[first + 1], fracX);
            var far = Mathf.Lerp(_ground[second], _ground[second + 1], fracX);
            return Mathf.Lerp(near, far, Mathf.Clamp01(gridZ - cellZ));
        }

        public bool IsBlocked(int cell)
        {
            return _blocked[cell];
        }

        public void SetBlocked(int cell, bool isBlocked)
        {
            _blocked[cell] = isBlocked;
        }

        public bool Contains(Vector3 world)
        {
            var offsetX = (world.x - _originX) / CellSize;
            var offsetZ = (world.z - _originZ) / CellSize;
            return offsetX >= 0f && offsetX < Width && offsetZ >= 0f && offsetZ < Height;
        }

        public bool IsWalkable(int cellX, int cellZ)
        {
            return cellX >= 0 && cellX < Width && cellZ >= 0 && cellZ < Height && !_blocked[(cellZ * Width) + cellX];
        }

        public bool IsWalkableAt(Vector3 world)
        {
            var cellX = Mathf.FloorToInt((world.x - _originX) / CellSize);
            var cellZ = Mathf.FloorToInt((world.z - _originZ) / CellSize);
            return IsWalkable(cellX, cellZ);
        }

        public int NearestWalkable(int cell)
        {
            if (!_blocked[cell])
            {
                return cell;
            }

            var maxRadius = Mathf.Max(Width, Height);
            for (var radius = 1; radius <= maxRadius; radius++)
            {
                var found = BestInRing(cell, radius);
                if (found >= 0)
                {
                    return found;
                }
            }

            return cell;
        }

        public bool HasLineOfSight(Vector3 from, Vector3 goal)
        {
            var flat = new Vector3(goal.x - from.x, 0f, goal.z - from.z);
            var steps = Mathf.CeilToInt(flat.magnitude / (CellSize * 0.5f));
            for (var step = 0; step <= steps; step++)
            {
                if (_blocked[ToCell(from + (flat * ((float)step / Mathf.Max(steps, 1))))])
                {
                    return false;
                }
            }

            return true;
        }

        private int BestInRing(int cell, int radius)
        {
            var best = -1;
            var bestDistance = int.MaxValue;
            for (var offsetZ = -radius; offsetZ <= radius; offsetZ++)
            {
                for (var offsetX = -radius; offsetX <= radius; offsetX++)
                {
                    var cellX = CellX(cell) + offsetX;
                    var cellZ = CellZ(cell) + offsetZ;
                    var distance = (offsetX * offsetX) + (offsetZ * offsetZ);
                    var isOnRing = Mathf.Max(Mathf.Abs(offsetX), Mathf.Abs(offsetZ)) == radius;
                    if (isOnRing && distance < bestDistance && IsWalkable(cellX, cellZ))
                    {
                        best = (cellZ * Width) + cellX;
                        bestDistance = distance;
                    }
                }
            }

            return best;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALS.Navigation
{
    public class FlowField
    {
        public const int Unreached = int.MaxValue;
        private const int StraightCost = 10;
        private const int DiagonalCost = 14;
        private static readonly int[] _stepX = { 1, -1, 0, 0, 1, 1, -1, -1 };
        private static readonly int[] _stepZ = { 0, 0, 1, -1, 1, -1, 1, -1 };

        private readonly NavGrid _grid;
        private readonly List<int> _sources = new List<int>();
        private readonly int[] _distance;
        private readonly int[] _queue;
        private readonly bool[] _isQueued;
        private int _head;
        private int _count;

        public FlowField(NavGrid grid)
        {
            _grid = grid;
            _distance = new int[grid.Count];
            _queue = new int[grid.Count];
            _isQueued = new bool[grid.Count];
        }

        public int Distance(int cell)
        {
            return _distance[cell];
        }

        public void Rebuild(IReadOnlyList<int> targetCells)
        {
            Array.Fill(_distance, Unreached);
            _sources.Clear();
            _head = 0;
            _count = 0;
            for (var index = 0; index < targetCells.Count; index++)
            {
                var source = _grid.NearestWalkable(targetCells[index]);
                _sources.Add(source);
                _distance[source] = 0;
                Enqueue(source);
            }

            while (_count > 0)
            {
                Relax(Dequeue());
            }
        }

        public Vector3 Direction(int cell)
        {
            if (_sources.Count == 0 || _distance[cell] == 0)
            {
                return Vector3.zero;
            }

            var best = cell;
            var bestDistance = _distance[cell];
            var cellX = _grid.CellX(cell);
            var cellZ = _grid.CellZ(cell);
            for (var step = 0; step < _stepX.Length; step++)
            {
                if (TryStep(cellX, cellZ, step, out var neighbour) && _distance[neighbour] < bestDistance)
                {
                    best = neighbour;
                    bestDistance = _distance[neighbour];
                }
            }

            var goal = best == cell ? _grid.CellCenter(_sources[0]) : _grid.CellCenter(best);
            return (goal - _grid.CellCenter(cell)).normalized;
        }

        private void Relax(int cell)
        {
            var cellX = _grid.CellX(cell);
            var cellZ = _grid.CellZ(cell);
            var width = _grid.Width;
            var hasEast = _grid.IsWalkable(cellX + 1, cellZ);
            var hasWest = _grid.IsWalkable(cellX - 1, cellZ);
            var hasNorth = _grid.IsWalkable(cellX, cellZ + 1);
            var hasSouth = _grid.IsWalkable(cellX, cellZ - 1);
            var straight = _distance[cell] + StraightCost;
            var diagonal = _distance[cell] + DiagonalCost;
            Visit(hasEast, cell + 1, straight);
            Visit(hasWest, cell - 1, straight);
            Visit(hasNorth, cell + width, straight);
            Visit(hasSouth, cell - width, straight);
            Visit(hasEast && hasNorth && !_grid.IsBlocked(cell + width + 1), cell + width + 1, diagonal);
            Visit(hasEast && hasSouth && !_grid.IsBlocked(cell - width + 1), cell - width + 1, diagonal);
            Visit(hasWest && hasNorth && !_grid.IsBlocked(cell + width - 1), cell + width - 1, diagonal);
            Visit(hasWest && hasSouth && !_grid.IsBlocked(cell - width - 1), cell - width - 1, diagonal);
        }

        private void Visit(bool isOpen, int neighbour, int cost)
        {
            if (isOpen && cost < _distance[neighbour])
            {
                _distance[neighbour] = cost;
                Enqueue(neighbour);
            }
        }

        private bool TryStep(int cellX, int cellZ, int step, out int neighbour)
        {
            var nextX = cellX + _stepX[step];
            var nextZ = cellZ + _stepZ[step];
            neighbour = (nextZ * _grid.Width) + nextX;
            var isDiagonal = step >= 4;
            var isCornerClear = !isDiagonal || (_grid.IsWalkable(nextX, cellZ) && _grid.IsWalkable(cellX, nextZ));
            return isCornerClear && _grid.IsWalkable(nextX, nextZ);
        }

        private void Enqueue(int cell)
        {
            if (_isQueued[cell])
            {
                return;
            }

            _isQueued[cell] = true;
            _queue[WrapIndex(_head + _count)] = cell;
            _count++;
        }

        private int WrapIndex(int index)
        {
            return index >= _queue.Length ? index - _queue.Length : index;
        }

        private int Dequeue()
        {
            var cell = _queue[_head];
            _head = WrapIndex(_head + 1);
            _count--;
            _isQueued[cell] = false;
            return cell;
        }
    }
}

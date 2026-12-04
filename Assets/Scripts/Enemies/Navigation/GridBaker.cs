using UnityEngine;

namespace ALS.Navigation
{
    public class GridBaker
    {
        private readonly NavSettings _settings;

        public GridBaker(NavSettings settings)
        {
            _settings = settings;
        }

        public void Bake(FlowLayer layer, Bounds region)
        {
            var grid = layer.Grid;
            var first = grid.ToCell(region.min);
            var last = grid.ToCell(region.max);
            var half = (_settings.CellSize * 0.5f) + layer.Radius;
            var extents = new Vector3(half, _settings.ProbeHalfHeight, half);
            for (var cellZ = grid.CellZ(first); cellZ <= grid.CellZ(last); cellZ++)
            {
                for (var cellX = grid.CellX(first); cellX <= grid.CellX(last); cellX++)
                {
                    BakeCell(grid, (cellZ * grid.Width) + cellX, extents);
                }
            }
        }

        private void BakeCell(NavGrid grid, int cell, Vector3 extents)
        {
            var column = grid.CellCenter(cell);
            var start = column + (Vector3.up * _settings.GroundProbeTop);
            var hasGround = Physics.Raycast(
                start,
                Vector3.down,
                out var hit,
                _settings.GroundProbeRange,
                _settings.GroundMask,
                QueryTriggerInteraction.Ignore
            );
            if (!hasGround)
            {
                grid.SetBlocked(cell, true);
                return;
            }

            grid.SetGround(cell, hit.point.y);
            var center = new Vector3(column.x, hit.point.y + _settings.ProbeHeight, column.z);
            var isSteep = hit.normal.y < _settings.MinGroundNormal;
            var isObstructed = Physics.CheckBox(
                center,
                extents,
                Quaternion.identity,
                _settings.ObstacleMask,
                QueryTriggerInteraction.Ignore
            );
            grid.SetBlocked(cell, isSteep || isObstructed);
        }
    }
}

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
                    var cell = (cellZ * grid.Width) + cellX;
                    var center = grid.CellCenter(cell) + (Vector3.up * _settings.ProbeHeight);
                    var isBlocked = Physics.CheckBox(
                        center,
                        extents,
                        Quaternion.identity,
                        _settings.ObstacleMask,
                        QueryTriggerInteraction.Ignore
                    );
                    grid.SetBlocked(cell, isBlocked);
                }
            }
        }
    }
}

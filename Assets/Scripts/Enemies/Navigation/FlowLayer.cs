using UnityEngine;

namespace ALS.Navigation
{
    public class FlowLayer
    {
        private readonly float _directRange;

        public FlowLayer(NavGrid grid, float radius, float directRange)
        {
            Grid = grid;
            Radius = radius;
            Field = new FlowField(grid);
            _directRange = directRange;
        }

        public NavGrid Grid { get; }

        public FlowField Field { get; }

        public float Radius { get; }

        public Vector3 Grounded(Vector3 position, float offset)
        {
            if (Grid.Contains(position))
            {
                position.y = Grid.GroundHeight(position) + offset;
            }

            return position;
        }

        public Vector3 Heading(Vector3 position, Vector3 target)
        {
            var flat = new Vector3(target.x - position.x, 0f, target.z - position.z);
            if (flat.sqrMagnitude <= _directRange * _directRange && Grid.HasLineOfSight(position, target))
            {
                return flat.normalized;
            }

            return Field.Direction(Grid.ToCell(position));
        }
    }
}

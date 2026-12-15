using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public class GhostMeleeProbe
    {
        private readonly ITargetSource _targets;
        private readonly float _range;
        private readonly float _arcDegrees;

        public GhostMeleeProbe(ITargetSource targets, float range, float arcDegrees)
        {
            _targets = targets;
            _range = range;
            _arcDegrees = arcDegrees;
        }

        public bool HasTarget(Vector3 origin, Vector3 forward)
        {
            var count = _targets.Count;
            for (var index = 0; index < count; index++)
            {
                if (MeleeArc.IsWithinArc(_targets.PositionAt(index) - origin, forward, _range, _arcDegrees))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossDash
    {
        private const int LandingTries = 8;
        private const float LandingStep = 45f;

        private readonly BossRig _rig;

        internal BossDash(BossRig rig)
        {
            _rig = rig;
        }

        internal BossArea Advance(BossArea lane, float step)
        {
            var next = _rig.Flow.Grounded(_rig.Body.position + (lane.Heading * step), 0f);
            if (_rig.Flow.Grid.IsWalkableAt(next))
            {
                _rig.Body.position = next;
            }

            var size = new Vector2(0f, lane.Width * 0.5f);
            return new BossArea(BossShape.Circle, _rig.Body.position, lane.Heading, size);
        }

        internal BossArea Landing(BossSight sight, BossMove move)
        {
            var spot = sight.Origin;
            for (var index = 0; index < LandingTries; index++)
            {
                var offset = BossAim.Rotate(sight.Heading, BossAim.FanAngle(index, LandingStep)) * move.Reach;
                var candidate = _rig.Flow.Grounded(sight.Target + offset, 0f);
                if (_rig.Flow.Grid.IsWalkableAt(candidate))
                {
                    spot = candidate;
                    break;
                }
            }

            return new BossArea(BossShape.Circle, spot, sight.Heading, new Vector2(0f, move.Width));
        }

        internal void Jump(Vector3 spot, Vector3 target)
        {
            _rig.Body.position = spot;
            var heading = Vector3.ProjectOnPlane(target - spot, Vector3.up);
            if (heading.sqrMagnitude > Mathf.Epsilon)
            {
                _rig.Body.rotation = Quaternion.LookRotation(heading);
            }
        }
    }
}

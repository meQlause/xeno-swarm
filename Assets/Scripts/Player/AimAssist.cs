using UnityEngine;

namespace ALS.Player
{
    public class AimAssist
    {
        private readonly float _maxAngle;
        private readonly float _maxDistanceSquared;

        public AimAssist(float maxAngle, float maxDistance)
        {
            _maxAngle = maxAngle;
            _maxDistanceSquared = maxDistance * maxDistance;
        }

        public Vector3 Resolve(Vector3 origin, Vector3 aim, Vector3[] targets, int count)
        {
            var best = aim;
            var bestDistance = float.MaxValue;
            for (var index = 0; index < count; index++)
            {
                var offset = targets[index] - origin;
                offset.y = 0f;
                var distance = offset.sqrMagnitude;
                if (distance <= 0f || distance >= bestDistance || distance > _maxDistanceSquared)
                {
                    continue;
                }

                if (Vector3.Angle(aim, offset) <= _maxAngle)
                {
                    best = offset.normalized;
                    bestDistance = distance;
                }
            }

            return best;
        }
    }
}

using UnityEngine;

namespace ALS.Core
{
    public static class NearestRule
    {
        public const int NoTarget = -1;

        public static int Index(Vector3 origin, ITargetSource targets)
        {
            var bestIndex = NoTarget;
            var bestDistance = float.MaxValue;
            for (var index = 0; index < targets.Count; index++)
            {
                var offset = targets.PositionAt(index) - origin;
                offset.y = 0f;
                var distance = offset.sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestIndex = index;
                }
            }

            return bestIndex;
        }
    }
}

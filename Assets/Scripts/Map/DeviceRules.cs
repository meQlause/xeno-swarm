using System.Collections.Generic;
using UnityEngine;

namespace ALS.Map
{
    public static class DeviceRules
    {
        public static int NearestIndex(Vector3 origin, IReadOnlyList<Vector3> points, float range)
        {
            var best = -1;
            var bestSquared = range * range;
            for (var index = 0; index < points.Count; index++)
            {
                var squared = (points[index] - origin).sqrMagnitude;
                if (squared <= bestSquared)
                {
                    best = index;
                    bestSquared = squared;
                }
            }

            return best;
        }
    }
}

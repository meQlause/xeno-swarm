using System;
using UnityEngine;

namespace ALS.Weapons
{
    public static class ArcChainRules
    {
        public static int NextTarget(Vector3 from, ReadOnlySpan<Vector3> positions, Span<bool> visited, float maxRange)
        {
            var best = -1;
            var bestSqr = maxRange * maxRange;
            for (var index = 0; index < positions.Length; index++)
            {
                if (visited[index])
                {
                    continue;
                }

                var offset = positions[index] - from;
                offset.y = 0f;
                if (offset.sqrMagnitude <= bestSqr)
                {
                    bestSqr = offset.sqrMagnitude;
                    best = index;
                }
            }

            if (best >= 0)
            {
                visited[best] = true;
            }

            return best;
        }

        public static float ChainDamageScale(int hopIndex, float falloff = 0.85f)
        {
            if (hopIndex <= 0)
            {
                return 1f;
            }

            return Mathf.Max(0.4f, Mathf.Pow(falloff, hopIndex));
        }
    }
}

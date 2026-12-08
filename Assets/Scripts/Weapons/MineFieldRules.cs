using System;
using UnityEngine;

namespace ALS.Weapons
{
    public static class MineFieldRules
    {
        public static int EvictCount(int activeCount, int maxActive)
        {
            var limit = Math.Max(1, maxActive);
            return Math.Max(0, activeCount + 1 - limit);
        }

        public static bool IsTriggered(Vector3 minePosition, Vector3 enemyPosition, float triggerRadius)
        {
            var offset = enemyPosition - minePosition;
            offset.y = 0f;
            return offset.sqrMagnitude <= triggerRadius * triggerRadius;
        }

        public static int OldestIndex(ReadOnlySpan<float> ages)
        {
            var best = -1;
            var maxAge = float.MinValue;
            for (var index = 0; index < ages.Length; index++)
            {
                if (ages[index] > maxAge)
                {
                    maxAge = ages[index];
                    best = index;
                }
            }

            return best;
        }
    }
}

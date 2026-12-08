using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALS.Map
{
    public static class HazardRules
    {
        public static bool InCone(Vector3 origin, Vector3 forward, Vector3 point, HazardCone cone)
        {
            var offset = point - origin;
            offset.y = 0f;
            forward.y = 0f;
            if (offset.sqrMagnitude > cone.Range * cone.Range)
            {
                return false;
            }

            return Mathf.Approximately(offset.sqrMagnitude, 0f)
                || Vector3.Angle(forward, offset) <= cone.HalfAngleDegrees;
        }

        public static int ShrapnelHits(float distance, float range, int shards)
        {
            var reach = 1f - Mathf.Clamp01(range <= 0f ? 1f : distance / range);
            return Math.Max(1, (int)Math.Ceiling(shards * reach));
        }

        public static int CapacitorDamage(int baseDamage, bool isInWater, float waterMultiplier)
        {
            return isInWater ? (int)Math.Round(baseDamage * waterMultiplier) : baseDamage;
        }

        public static int TickDamage(int damagePerSecond, float tickSeconds)
        {
            return Math.Max(1, (int)Math.Round(damagePerSecond * tickSeconds));
        }

        public static Vector3 LaunchVelocity(Vector3 start, Vector3 target, float seconds)
        {
            var offset = target - start;
            offset.y = 0f;
            return seconds <= 0f ? Vector3.zero : offset / seconds;
        }

        public static void ChainTargets(
            Vector3 origin,
            IReadOnlyList<Vector3> candidates,
            ChainSpec spec,
            List<int> result
        )
        {
            result.Clear();
            var current = origin;
            for (var hop = 0; hop < spec.MaxTargets; hop++)
            {
                var next = NearestUnvisited(current, candidates, spec.HopRange, result);
                if (next < 0)
                {
                    return;
                }

                result.Add(next);
                current = candidates[next];
            }
        }

        private static int NearestUnvisited(
            Vector3 from,
            IReadOnlyList<Vector3> candidates,
            float range,
            List<int> visited
        )
        {
            var best = -1;
            var bestSquared = range * range;
            for (var index = 0; index < candidates.Count; index++)
            {
                var squared = (candidates[index] - from).sqrMagnitude;
                if (squared <= bestSquared && !visited.Contains(index))
                {
                    best = index;
                    bestSquared = squared;
                }
            }

            return best;
        }
    }
}

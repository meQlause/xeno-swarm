using System;
using ALS.Core;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public static class WavePodRules
    {
        private const int PodSampleAttempts = 16;

        public static bool ShouldSpawnPod(int waveCleared, int interval) =>
            waveCleared >= 1 && interval > 0 && (waveCleared - 1) % interval == 0;

        public static bool ShouldDropAmmo(WeaponLoadout loadout, float chance, float lowShare, float roll)
        {
            if (loadout == null || !loadout.HasHeavy || roll >= chance)
            {
                return false;
            }

            var isLowReserve = loadout.Reserve <= Mathf.FloorToInt(loadout.MaxReserve * lowShare);
            return isLowReserve || loadout.Magazine == 0;
        }

        public static Vector3 PickPodPosition(
            Vector3 origin,
            Vector2 radiusRange,
            Func<Vector3, bool> isWalkable,
            IRandomSource random
        )
        {
            var minRadius = Mathf.Min(radiusRange.x, radiusRange.y);
            var maxRadius = Mathf.Max(minRadius, radiusRange.y);
            for (var attempt = 0; attempt < PodSampleAttempts; attempt++)
            {
                var angle = random.NextValue() * Mathf.PI * 2f;
                var radius = Mathf.Lerp(minRadius, maxRadius, random.NextValue());
                var offset = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                var candidate = origin + offset;
                if (isWalkable == null || isWalkable(candidate))
                {
                    return candidate;
                }
            }

            var inward = new Vector3(-origin.x, 0f, -origin.z);
            var fallbackDir = inward.sqrMagnitude > 0.01f ? inward.normalized : Vector3.forward;
            return origin + (fallbackDir * minRadius);
        }
    }
}

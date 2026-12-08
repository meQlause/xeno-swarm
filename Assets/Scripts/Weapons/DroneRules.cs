using System;
using UnityEngine;

namespace ALS.Weapons
{
    public static class DroneRules
    {
        public static Vector3 OrbitPosition(
            Vector3 ownerPosition,
            float angleRadians,
            float orbitRadius,
            float hoverHeight
        )
        {
            var xOffset = Mathf.Cos(angleRadians) * orbitRadius;
            var zOffset = Mathf.Sin(angleRadians) * orbitRadius;
            return ownerPosition + new Vector3(xOffset, hoverHeight, zOffset);
        }

        public static float AdvanceAngle(float angleRadians, float angularSpeed, float deltaTime)
        {
            var twoPi = Mathf.PI * 2f;
            var next = (angleRadians + (angularSpeed * deltaTime)) % twoPi;
            return next < 0f ? next + twoPi : next;
        }

        public static int NearestTargetIndex(Vector3 dronePosition, ReadOnlySpan<Vector3> targets, float range)
        {
            var best = -1;
            var bestSqr = range * range;
            for (var index = 0; index < targets.Length; index++)
            {
                var offset = targets[index] - dronePosition;
                offset.y = 0f;
                if (offset.sqrMagnitude <= bestSqr)
                {
                    bestSqr = offset.sqrMagnitude;
                    best = index;
                }
            }

            return best;
        }
    }
}

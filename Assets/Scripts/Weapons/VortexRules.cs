using System;
using UnityEngine;

namespace ALS.Weapons
{
    public static class VortexRules
    {
        public static Vector3 PullStep(Vector3 targetPosition, Vector3 center, float pullSpeed, float deltaTime)
        {
            if (pullSpeed <= 0f || deltaTime <= 0f)
            {
                return Vector3.zero;
            }

            var offset = center - targetPosition;
            offset.y = 0f;
            var distance = offset.magnitude;
            if (distance <= 0.001f)
            {
                return Vector3.zero;
            }

            var step = Math.Min(distance, pullSpeed * deltaTime);
            return offset * (step / distance);
        }

        public static float FalloffWeight(float distance, float radius)
        {
            if (radius <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(1f - (distance / radius));
        }
    }
}

using UnityEngine;

namespace ALS.Core
{
    public static class MeleeArc
    {
        private const float FlatEpsilon = 0.0001f;

        public static bool IsWithinArc(Vector3 offset, Vector3 forward, float range, float arcDegrees)
        {
            offset.y = 0f;
            var distanceSquared = offset.sqrMagnitude;
            if (distanceSquared > range * range)
            {
                return false;
            }

            if (distanceSquared <= FlatEpsilon)
            {
                return true;
            }

            var flatForward = FlatForward(forward, Vector3.forward);
            return Vector3.Dot(flatForward, offset.normalized) >= Mathf.Cos(arcDegrees * 0.5f * Mathf.Deg2Rad);
        }

        public static Vector3 FlatForward(Vector3 forward, Vector3 fallback)
        {
            forward.y = 0f;
            if (forward.sqrMagnitude > FlatEpsilon)
            {
                return forward.normalized;
            }

            fallback.y = 0f;
            return fallback.sqrMagnitude > FlatEpsilon ? fallback.normalized : Vector3.forward;
        }
    }
}

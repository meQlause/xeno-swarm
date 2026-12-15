using UnityEngine;

namespace ALS.Weapons
{
    public static class ShotRules
    {
        public static bool IsOriginPlausible(Vector3 origin, Vector3 avatarPosition, float maxDistance)
        {
            var offset = origin - avatarPosition;
            offset.y = 0f;
            return offset.sqrMagnitude <= maxDistance * maxDistance;
        }

        public static Vector3 DirectionFromYaw(float yawDegrees)
        {
            var radians = yawDegrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
        }

        public static float YawOf(Vector3 direction)
        {
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }
    }
}

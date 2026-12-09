using UnityEngine;

namespace ALS.UI
{
    public static class RadarMath
    {
        private const float MinimumRange = 0.001f;
        private const float DirectionEpsilon = 0.000001f;
        private const float UpwardOffsetDegrees = 90f;

        public static RadarSample Project(Vector3 playerPosition, Vector3 targetPosition, float cameraYaw, float range)
        {
            var deltaX = targetPosition.x - playerPosition.x;
            var deltaZ = targetPosition.z - playerPosition.z;
            var distance = Mathf.Sqrt((deltaX * deltaX) + (deltaZ * deltaZ));
            var radians = cameraYaw * Mathf.Deg2Rad;
            var cos = Mathf.Cos(radians);
            var sin = Mathf.Sin(radians);
            var right = (deltaX * cos) - (deltaZ * sin);
            var forward = (deltaX * sin) + (deltaZ * cos);
            var safeRange = Mathf.Max(MinimumRange, range);
            var normX = right / safeRange;
            var normY = forward / safeRange;
            var magSq = (normX * normX) + (normY * normY);
            var isInRange = magSq <= 1f;
            var offset = isInRange ? new Vector2(normX, normY) : new Vector2(normX, normY) / Mathf.Sqrt(magSq);
            var rimAngle =
                magSq > DirectionEpsilon ? (Mathf.Atan2(normY, normX) * Mathf.Rad2Deg) - UpwardOffsetDegrees : 0f;
            return new RadarSample(distance, isInRange, offset, rimAngle);
        }

        public static float PlayerArrowAngle(float playerYaw, float cameraYaw)
        {
            return cameraYaw - playerYaw;
        }

        public static int DisplayMeters(float distanceMeters)
        {
            return Mathf.Max(0, Mathf.RoundToInt(distanceMeters));
        }
    }
}

using UnityEngine;

namespace ALS.Critters
{
    public static class CritterRules
    {
        public static Vector3 OrbitPosition(Vector3 center, float radius, float angle)
        {
            return new Vector3(
                center.x + (Mathf.Cos(angle) * radius),
                center.y,
                center.z + (Mathf.Sin(angle) * radius)
            );
        }

        public static float Bob(float amplitude, float frequency, float clock)
        {
            return Mathf.Sin(clock * frequency) * amplitude;
        }

        public static bool IsThreatened(Vector3 self, Vector3 threat, float radius)
        {
            var offset = threat - self;
            offset.y = 0f;
            return offset.sqrMagnitude <= radius * radius;
        }

        public static Vector3 FleeDirection(Vector3 self, Vector3 threat)
        {
            var away = self - threat;
            away.y = 0f;
            return away.sqrMagnitude < Mathf.Epsilon ? Vector3.forward : away.normalized;
        }

        public static Vector3 WanderPoint(Vector3 home, float radius, float unitAngle, float unitDistance)
        {
            var angle = unitAngle * Mathf.PI * 2f;
            var distance = Mathf.Sqrt(unitDistance) * radius;
            return new Vector3(home.x + (Mathf.Cos(angle) * distance), home.y, home.z + (Mathf.Sin(angle) * distance));
        }
    }
}

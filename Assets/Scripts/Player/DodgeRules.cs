using UnityEngine;

namespace ALS.Player
{
    public static class DodgeRules
    {
        private const float FullTurnDegrees = 360f;

        public static float RollAngle(float progress)
        {
            return FullTurnDegrees * Mathf.SmoothStep(0f, 1f, progress);
        }

        public static float TuckScale(float progress, float tuck, float edge)
        {
            var blend = Mathf.SmoothStep(0f, 1f, Mathf.Min(progress, 1f - progress) / edge);
            return Mathf.Lerp(1f, tuck, blend);
        }

        public static float ArcHeight(float progress, float peakHeight)
        {
            return 4f * peakHeight * progress * (1f - progress);
        }

        public static Vector3 ResolveDirection(Vector3 stick, Vector3 facing, float threshold)
        {
            var source = stick.magnitude > threshold ? stick : facing;
            source.y = 0f;
            return source.normalized;
        }
    }
}

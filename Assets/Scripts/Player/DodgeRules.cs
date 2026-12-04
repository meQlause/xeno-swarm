using UnityEngine;

namespace ALS.Player
{
    public static class DodgeRules
    {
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

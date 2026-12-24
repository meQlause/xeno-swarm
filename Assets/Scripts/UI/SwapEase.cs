using UnityEngine;

namespace ALS.UI
{
    public static class SwapEase
    {
        public static float Smooth(float share)
        {
            var clamped = Mathf.Clamp01(share);
            return clamped * clamped * (3f - (2f * clamped));
        }

        public static float Overshoot(float share, float strength)
        {
            var left = Mathf.Clamp01(share) - 1f;
            return 1f + (left * left * (((strength + 1f) * left) + strength));
        }
    }
}

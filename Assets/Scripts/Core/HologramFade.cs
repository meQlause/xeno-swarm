using System;

namespace ALS.Core
{
    public static class HologramFade
    {
        public static float Alpha(float elapsed, float total, float fadeSeconds)
        {
            if (elapsed < 0f || elapsed >= total)
            {
                return 0f;
            }

            var fadeIn = Math.Min(1f, elapsed / fadeSeconds);
            var fadeOut = Math.Min(1f, (total - elapsed) / fadeSeconds);
            return Math.Min(fadeIn, fadeOut);
        }

        public static float Sweep(float elapsed, float sweepSeconds)
        {
            return sweepSeconds <= 0f ? 1f : Math.Max(0f, Math.Min(1f, elapsed / sweepSeconds));
        }
    }
}

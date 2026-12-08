using UnityEngine;

namespace ALS.Feedback
{
    public static class PopArc
    {
        public static float Progress(float elapsed, float duration)
        {
            return duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
        }

        public static float Height(float progress, float peak)
        {
            return 4f * peak * progress * (1f - progress);
        }

        public static float Reach(float progress)
        {
            return 1f - ((1f - progress) * (1f - progress));
        }
    }
}

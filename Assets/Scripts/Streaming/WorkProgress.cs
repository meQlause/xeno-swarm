using UnityEngine;

namespace ALS.Streaming
{
    public static class WorkProgress
    {
        public static float Done(int total, int pending, float current) =>
            total <= 0 ? 1f : Mathf.Clamp01(1f - ((pending - current) / total));
    }
}

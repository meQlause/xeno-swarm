using UnityEngine;

namespace ALS.Map
{
    public static class GlowPulseRules
    {
        public static float Scale(float time, float speed, float depth)
        {
            return 1f + (Mathf.Sin(time * speed) * depth);
        }
    }
}

using UnityEngine;

namespace ALS.Player
{
    public static class JumpRules
    {
        public static float Height(float progress, float peak, float riseFraction)
        {
            var clamped = Mathf.Clamp01(progress);
            if (clamped < riseFraction)
            {
                var burn = 1f - (clamped / riseFraction);
                return peak * (1f - (burn * burn));
            }

            var fall = (clamped - riseFraction) / (1f - riseFraction);
            return peak * (1f - (fall * fall));
        }

        public static bool IsOutOfReach(float height, float reachHeight)
        {
            return height > reachHeight;
        }

        public static float Refill(float cooldownFill)
        {
            return 1f - cooldownFill;
        }
    }
}

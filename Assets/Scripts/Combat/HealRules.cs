using System;

namespace ALS.Combat
{
    public static class HealRules
    {
        public static int Amount(int maxHealth, float fraction)
        {
            return Math.Max(1, (int)Math.Ceiling((maxHealth * fraction) - 0.001f));
        }
    }
}

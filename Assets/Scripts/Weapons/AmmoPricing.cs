using System;

namespace ALS.Weapons
{
    public static class AmmoPricing
    {
        public static int RefillCost(int missingRounds, int totalRounds, int fullRefillPrice)
        {
            if (missingRounds <= 0 || totalRounds <= 0)
            {
                return 0;
            }

            var share = Math.Min(1f, missingRounds / (float)totalRounds);
            return Math.Max(1, (int)Math.Ceiling(fullRefillPrice * share));
        }
    }
}

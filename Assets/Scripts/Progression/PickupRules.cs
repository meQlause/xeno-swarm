using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    public static class PickupRules
    {
        public static int RollScrapDrop(IRandomSource random, float chance, int minimum, int maximum)
        {
            if (random.NextValue() >= chance)
            {
                return 0;
            }

            return minimum + Mathf.Min(maximum - minimum, (int)(random.NextValue() * (maximum - minimum + 1)));
        }

        public static int Gain(int amount, Currency currency, StatModifiers stats)
        {
            return currency == Currency.Scrap ? Scaled(amount, stats.ScrapGainBonus) : amount;
        }

        public static int Scaled(int amount, float bonus)
        {
            return Mathf.CeilToInt((amount * (1f + bonus)) - 0.001f);
        }
    }
}

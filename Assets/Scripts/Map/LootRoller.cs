using ALS.Core;

namespace ALS.Map
{
    public static class LootRoller
    {
        public static LootDrop Roll(IRandomSource random, ScrapOption[] options, float medkitChance)
        {
            var scrap = PickScrap(random, options);
            return new LootDrop(scrap, random.NextValue() < medkitChance);
        }

        public static int Between(IRandomSource random, int minimum, int maximum)
        {
            return minimum + System.Math.Min(maximum - minimum, (int)(random.NextValue() * (maximum - minimum + 1)));
        }

        private static int PickScrap(IRandomSource random, ScrapOption[] options)
        {
            var total = 0f;
            foreach (var option in options)
            {
                total += option.Weight;
            }

            var roll = random.NextValue() * total;
            foreach (var option in options)
            {
                roll -= option.Weight;
                if (roll < 0f)
                {
                    return option.Amount;
                }
            }

            return 0;
        }
    }
}

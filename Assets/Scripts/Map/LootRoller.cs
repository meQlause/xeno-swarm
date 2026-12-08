using ALS.Core;

namespace ALS.Map
{
    public static class LootRoller
    {
        public static LootDrop Roll(IRandomSource random, ScrapOption[] options, float medkitChance, float ammoChance)
        {
            var scrap = PickScrap(random, options);
            var hasMedkit = random.NextValue() < medkitChance;
            return new LootDrop(scrap, hasMedkit, random.NextValue() < ammoChance);
        }

        public static ItemDrop RollItem(IRandomSource random, ItemOption[] options, float chance)
        {
            if (options == null || options.Length == 0 || random.NextValue() >= chance)
            {
                return default;
            }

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
                    return new ItemDrop(
                        option.Kind,
                        Between(random, option.MinAmount, option.MaxAmount),
                        option.LoreId
                    );
                }
            }

            return default;
        }

        public static int RollEmber(IRandomSource random, float chance, int amount)
        {
            return chance > 0f && random.NextValue() < chance ? amount : 0;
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

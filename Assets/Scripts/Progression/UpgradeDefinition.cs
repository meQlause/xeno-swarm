using ALS.Core;

namespace ALS.Progression
{
    public readonly struct UpgradeDefinition
    {
        public UpgradeDefinition(string id, Rarity rarity, int maxStacks)
        {
            UpgradeId = id;
            Rarity = rarity;
            MaxStacks = maxStacks;
        }

        public string UpgradeId { get; }

        public Rarity Rarity { get; }

        public int MaxStacks { get; }
    }
}

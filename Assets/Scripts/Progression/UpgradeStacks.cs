using System.Collections.Generic;

namespace ALS.Progression
{
    public class UpgradeStacks
    {
        private readonly Dictionary<string, int> _counts = new Dictionary<string, int>();

        public int CountOf(UpgradeDefinition definition)
        {
            return _counts.TryGetValue(definition.UpgradeId, out var count) ? count : 0;
        }

        public void Clear() => _counts.Clear();

        public bool CanOffer(UpgradeDefinition definition)
        {
            return CountOf(definition) < definition.MaxStacks;
        }

        public void Take(UpgradeDefinition definition)
        {
            if (CanOffer(definition))
            {
                _counts[definition.UpgradeId] = CountOf(definition) + 1;
            }
        }
    }
}

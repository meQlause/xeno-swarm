using System.Collections.Generic;
using ALS.Core;

namespace ALS.Progression
{
    public class CardRoller
    {
        private const int RarityCount = (int)Rarity.Legendary + 1;

        private readonly IRandomSource _random;
        private readonly RarityWeights _weights;
        private IReadOnlyList<UpgradeDefinition> _pool;
        private UpgradeStacks _stacks;
        private UpgradeDefinition[] _results;
        private int _filled;

        public CardRoller(IRandomSource random, RarityWeights weights)
        {
            _random = random;
            _weights = weights;
        }

        public int Roll(IReadOnlyList<UpgradeDefinition> pool, UpgradeStacks stacks, UpgradeDefinition[] results)
        {
            _pool = pool;
            _stacks = stacks;
            _results = results;
            _filled = 0;
            while (_filled < _results.Length && TryPickCard())
            {
                _filled++;
            }

            return _filled;
        }

        private bool TryPickCard()
        {
            var start = (int)RollRarity();
            for (var step = 0; step < RarityCount; step++)
            {
                var rarity = (Rarity)((start + step) % RarityCount);
                var available = CountAvailable(rarity);
                if (available > 0)
                {
                    _results[_filled] = NthAvailable(rarity, (int)(_random.NextValue() * available));
                    return true;
                }
            }

            return false;
        }

        private Rarity RollRarity()
        {
            var remaining = _random.NextValue() * _weights.Total;
            for (var index = 0; index < RarityCount - 1; index++)
            {
                remaining -= _weights.WeightOf((Rarity)index);
                if (remaining < 0f)
                {
                    return (Rarity)index;
                }
            }

            return Rarity.Legendary;
        }

        private int CountAvailable(Rarity rarity)
        {
            var count = 0;
            for (var index = 0; index < _pool.Count; index++)
            {
                if (IsAvailable(_pool[index], rarity))
                {
                    count++;
                }
            }

            return count;
        }

        private UpgradeDefinition NthAvailable(Rarity rarity, int nth)
        {
            for (var index = 0; index < _pool.Count; index++)
            {
                if (IsAvailable(_pool[index], rarity) && nth-- == 0)
                {
                    return _pool[index];
                }
            }

            return default;
        }

        private bool IsAvailable(UpgradeDefinition definition, Rarity rarity)
        {
            return definition.Rarity == rarity && _stacks.CanOffer(definition) && !IsAlreadyPicked(definition);
        }

        private bool IsAlreadyPicked(UpgradeDefinition definition)
        {
            for (var index = 0; index < _filled; index++)
            {
                if (_results[index].UpgradeId == definition.UpgradeId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

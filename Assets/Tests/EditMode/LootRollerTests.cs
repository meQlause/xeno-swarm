using ALS.Core;
using ALS.Map;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class LootRollerTests
    {
        private static readonly ScrapOption[] _options =
        {
            new ScrapOption(0, 1f),
            new ScrapOption(5, 2f),
            new ScrapOption(20, 1f),
        };

        [TestCase(0.1f, 0)]
        [TestCase(0.5f, 5)]
        [TestCase(0.99f, 20)]
        public void ScrapFollowsTheWeights(float roll, int expected)
        {
            var loot = LootRoller.Roll(new SequenceRandom(roll, 0.9f, 0.9f), _options, 0.5f, 0.25f);
            Assert.AreEqual(expected, loot.Scrap);
        }

        [Test]
        public void MedkitDropsOnlyBelowTheChance()
        {
            Assert.IsTrue(LootRoller.Roll(new SequenceRandom(0.1f, 0.2f, 0.9f), _options, 0.25f, 0.25f).HasMedkit);
            Assert.IsFalse(LootRoller.Roll(new SequenceRandom(0.1f, 0.3f, 0.9f), _options, 0.25f, 0.25f).HasMedkit);
        }

        [Test]
        public void AmmoDropsOnlyBelowTheChance()
        {
            Assert.IsTrue(LootRoller.Roll(new SequenceRandom(0.1f, 0.9f, 0.2f), _options, 0.25f, 0.25f).HasAmmo);
            Assert.IsFalse(LootRoller.Roll(new SequenceRandom(0.1f, 0.9f, 0.3f), _options, 0.25f, 0.25f).HasAmmo);
        }

        [TestCase(0f, 2)]
        [TestCase(0.99f, 3)]
        public void BetweenStaysInsideTheRange(float roll, int expected)
        {
            Assert.AreEqual(expected, LootRoller.Between(new SequenceRandom(roll), 2, 3));
        }

        private sealed class SequenceRandom : IRandomSource
        {
            private readonly float[] _values;
            private int _index;

            public SequenceRandom(params float[] values)
            {
                _values = values;
            }

            public float NextValue()
            {
                return _values[_index++];
            }
        }
    }
}

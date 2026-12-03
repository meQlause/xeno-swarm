using System;
using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class CardRollerTests
    {
        private static readonly UpgradeDefinition _sharpRounds = new UpgradeDefinition("sharp", Rarity.Common, 5);
        private static readonly UpgradeDefinition _rapidFire = new UpgradeDefinition("rapid", Rarity.Common, 5);
        private static readonly UpgradeDefinition _lightBoots = new UpgradeDefinition("boots", Rarity.Common, 3);
        private static readonly UpgradeDefinition _thickArmor = new UpgradeDefinition("armor", Rarity.Common, 5);
        private static readonly UpgradeDefinition _magnet = new UpgradeDefinition("magnet", Rarity.Common, 3);
        private static readonly UpgradeDefinition _weakSpot = new UpgradeDefinition("weak", Rarity.Rare, 4);
        private static readonly UpgradeDefinition _piercing = new UpgradeDefinition("pierce", Rarity.Rare, 3);
        private static readonly UpgradeDefinition _nanobots = new UpgradeDefinition("nano", Rarity.Rare, 3);
        private static readonly UpgradeDefinition _tripleTap = new UpgradeDefinition("triple", Rarity.Epic, 2);
        private static readonly UpgradeDefinition _blastRadius = new UpgradeDefinition("blast", Rarity.Legendary, 1);

        private readonly UpgradeDefinition[] _pool =
        {
            _sharpRounds,
            _rapidFire,
            _lightBoots,
            _thickArmor,
            _magnet,
            _weakSpot,
            _piercing,
            _nanobots,
            _tripleTap,
            _blastRadius,
        };

        private UpgradeStacks _stacks;

        [SetUp]
        public void SetUp()
        {
            _stacks = new UpgradeStacks();
        }

        [TestCase(0.1f, 0.5f, "boots")]
        [TestCase(0.7f, 0.0f, "weak")]
        [TestCase(0.7f, 0.99f, "nano")]
        [TestCase(0.95f, 0.0f, "triple")]
        [TestCase(0.99f, 0.0f, "blast")]
        public void RarityFollowsWeightsAndPickIsUniformWithinRarity(
            float rarityRoll,
            float pickRoll,
            string expectedId
        )
        {
            var results = new UpgradeDefinition[1];
            var count = Roller(rarityRoll, pickRoll).Roll(_pool, _stacks, results);
            Assert.AreEqual(1, count);
            Assert.AreEqual(expectedId, results[0].UpgradeId);
        }

        [Test]
        public void CardsAreDistinct()
        {
            var results = new UpgradeDefinition[3];
            var count = Roller(0.1f, 0f, 0.1f, 0f, 0.1f, 0f).Roll(_pool, _stacks, results);
            Assert.AreEqual(3, count);
            Assert.AreEqual("sharp", results[0].UpgradeId);
            Assert.AreEqual("rapid", results[1].UpgradeId);
            Assert.AreEqual("boots", results[2].UpgradeId);
        }

        [Test]
        public void MaxedUpgradesAreSkipped()
        {
            for (var index = 0; index < _sharpRounds.MaxStacks; index++)
            {
                _stacks.Take(_sharpRounds);
            }

            var results = new UpgradeDefinition[1];
            Roller(0.1f, 0f).Roll(_pool, _stacks, results);
            Assert.AreEqual("rapid", results[0].UpgradeId);
        }

        [Test]
        public void EmptyRarityFallsBackToNextAvailableRarity()
        {
            _stacks.Take(_tripleTap);
            _stacks.Take(_tripleTap);
            var results = new UpgradeDefinition[1];
            Roller(0.95f, 0f).Roll(_pool, _stacks, results);
            Assert.AreEqual("blast", results[0].UpgradeId);
        }

        [Test]
        public void FallbackWrapsAroundToCommon()
        {
            _stacks.Take(_blastRadius);
            var results = new UpgradeDefinition[1];
            Roller(0.99f, 0f).Roll(_pool, _stacks, results);
            Assert.AreEqual("sharp", results[0].UpgradeId);
        }

        [Test]
        public void ReturnsFewerCardsWhenPoolIsSmall()
        {
            var pool = new[] { _weakSpot, _blastRadius };
            var results = new UpgradeDefinition[3];
            var count = Roller(0.1f, 0f, 0.1f, 0f).Roll(pool, _stacks, results);
            Assert.AreEqual(2, count);
            Assert.AreEqual("weak", results[0].UpgradeId);
            Assert.AreEqual("blast", results[1].UpgradeId);
        }

        [Test]
        public void EmptyPoolReturnsZero()
        {
            var results = new UpgradeDefinition[3];
            Assert.AreEqual(0, Roller(0.1f).Roll(Array.Empty<UpgradeDefinition>(), _stacks, results));
        }

        private static CardRoller Roller(params float[] rolls)
        {
            return new CardRoller(new SequenceRandom(rolls), new RarityWeights(60f, 28f, 10f, 2f));
        }

        private class SequenceRandom : IRandomSource
        {
            private readonly float[] _rolls;
            private int _next;

            public SequenceRandom(float[] rolls)
            {
                _rolls = rolls;
            }

            public float NextValue()
            {
                return _rolls[_next++ % _rolls.Length];
            }
        }
    }
}

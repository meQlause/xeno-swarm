using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class PickupRulesTests
    {
        [Test]
        public void MagnetClassifiesByDistance()
        {
            Assert.AreEqual(MagnetState.Touching, PickupMagnet.Classify(0.5f, 0.6f, 4f));
            Assert.AreEqual(MagnetState.Pulling, PickupMagnet.Classify(3f, 0.6f, 4f));
            Assert.AreEqual(MagnetState.Idle, PickupMagnet.Classify(9f, 0.6f, 4f));
        }

        [Test]
        public void ScrapDropFailsWhenTheChanceRollIsTooHigh()
        {
            Assert.AreEqual(0, PickupRules.RollScrapDrop(new FixedRandom(0.5f), 0.25f, 1, 3));
        }

        [TestCase(0f, 1)]
        [TestCase(0.5f, 2)]
        [TestCase(0.999f, 3)]
        public void ScrapDropPicksAnAmountInsideTheRange(float amountRoll, int expected)
        {
            var amount = PickupRules.RollScrapDrop(new FixedRandom(0.1f, amountRoll), 0.25f, 1, 3);
            Assert.AreEqual(expected, amount);
        }

        [Test]
        public void ScavengerBonusRoundsUpSoSmallDropsStillGrow()
        {
            Assert.AreEqual(2, PickupRules.Scaled(1, 0.25f));
            Assert.AreEqual(5, PickupRules.Scaled(4, 0.25f));
            Assert.AreEqual(3, PickupRules.Scaled(3, 0f));
        }

        [Test]
        public void OnlyScrapGetsTheScrapBonus()
        {
            var stats = new StatModifiers();
            stats.Apply(UpgradeEffect.ScrapGain, 0.25f);
            Assert.AreEqual(5, PickupRules.Gain(4, Currency.Scrap, stats));
            Assert.AreEqual(4, PickupRules.Gain(4, Currency.Ember, stats));
        }

        private sealed class FixedRandom : IRandomSource
        {
            private readonly float[] _values;
            private int _next;

            public FixedRandom(params float[] values)
            {
                _values = values;
            }

            public float NextValue()
            {
                return _values[_next++];
            }
        }
    }
}

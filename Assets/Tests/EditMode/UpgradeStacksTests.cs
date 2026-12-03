using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class UpgradeStacksTests
    {
        private readonly UpgradeDefinition _boots = new UpgradeDefinition("boots", Rarity.Common, 2);
        private readonly UpgradeDefinition _magnet = new UpgradeDefinition("magnet", Rarity.Common, 3);
        private UpgradeStacks _stacks;

        [SetUp]
        public void SetUp()
        {
            _stacks = new UpgradeStacks();
        }

        [Test]
        public void NewUpgradeIsOfferedWithZeroStacks()
        {
            Assert.IsTrue(_stacks.CanOffer(_boots));
            Assert.AreEqual(0, _stacks.CountOf(_boots));
        }

        [Test]
        public void TakeCountsStacksPerUpgrade()
        {
            _stacks.Take(_boots);
            _stacks.Take(_magnet);
            _stacks.Take(_boots);
            Assert.AreEqual(2, _stacks.CountOf(_boots));
            Assert.AreEqual(1, _stacks.CountOf(_magnet));
        }

        [Test]
        public void MaxedUpgradeIsNotOffered()
        {
            _stacks.Take(_boots);
            _stacks.Take(_boots);
            Assert.IsFalse(_stacks.CanOffer(_boots));
            Assert.IsTrue(_stacks.CanOffer(_magnet));
        }

        [Test]
        public void TakeBeyondMaxDoesNothing()
        {
            _stacks.Take(_boots);
            _stacks.Take(_boots);
            _stacks.Take(_boots);
            Assert.AreEqual(2, _stacks.CountOf(_boots));
        }
    }
}

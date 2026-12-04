using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class UpgradeLedgerTests
    {
        private StoryInventory _inventory;
        private Wallet _wallet;
        private UpgradeLedger _ledger;

        [SetUp]
        public void SetUp()
        {
            _inventory = new StoryInventory();
            _wallet = new Wallet(_inventory);
            var tracks = new[]
            {
                new UpgradeTrackDef("damage", new[] { 10, 20, 30 }),
                new UpgradeTrackDef("heat", new[] { 5 }),
            };
            _ledger = new UpgradeLedger(tracks, _inventory, _wallet);
        }

        [Test]
        public void TiersAreBoughtInOrderForTheirScrapCost()
        {
            _wallet.Add(Currency.Scrap, 100);
            Assert.AreEqual(10, _ledger.NextCost("damage"));
            Assert.IsTrue(_ledger.TryBuy("damage"));
            Assert.AreEqual(1, _ledger.Tier("damage"));
            Assert.AreEqual(20, _ledger.NextCost("damage"));
            Assert.AreEqual(90, _wallet.Balance(Currency.Scrap));
        }

        [Test]
        public void CannotBuyWithoutScrapPastTheLastTierOrAnUnknownTrack()
        {
            Assert.IsFalse(_ledger.TryBuy("damage"));
            _wallet.Add(Currency.Scrap, 100);
            Assert.IsTrue(_ledger.TryBuy("heat"));
            Assert.IsTrue(_ledger.IsMaxed("heat"));
            Assert.IsFalse(_ledger.TryBuy("heat"));
            Assert.IsFalse(_ledger.TryBuy("missing"));
            Assert.AreEqual(95, _wallet.Balance(Currency.Scrap));
        }

        [Test]
        public void TiersSurviveInTheInventoryAndTracksStayIndependent()
        {
            _wallet.Add(Currency.Scrap, 100);
            _ledger.TryBuy("damage");
            _ledger.TryBuy("heat");
            _ledger.TryBuy("damage");
            Assert.AreEqual(2, _ledger.Tier("damage"));
            Assert.AreEqual(1, _ledger.Tier("heat"));
            Assert.AreEqual(3, _inventory.Upgrades.Count);
        }
    }
}

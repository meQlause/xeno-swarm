using ALS.Combat;
using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class MedkitTests
    {
        private StoryInventory _inventory;
        private Wallet _wallet;
        private MedkitStock _stock;

        [SetUp]
        public void SetUp()
        {
            _inventory = new StoryInventory();
            _wallet = new Wallet(_inventory);
            _stock = new MedkitStock(_inventory, _wallet, 2, 25);
        }

        [TestCase(100, 0.4f, 40)]
        [TestCase(120, 0.3f, 36)]
        [TestCase(7, 0.15f, 2)]
        [TestCase(1, 0.01f, 1)]
        public void HealAmountRoundsUpAndIsAtLeastOne(int max, float fraction, int expected)
        {
            Assert.AreEqual(expected, HealRules.Amount(max, fraction));
        }

        [Test]
        public void CheckpointHealNeverPassesMax()
        {
            var health = new Health(100);
            health.Damage(new DamageInfo(10, false, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero));
            health.Heal(HealRules.Amount(health.Max, 0.3f));
            Assert.AreEqual(100, health.Current);
        }

        [Test]
        public void BuyNeedsScrapAndRoom()
        {
            Assert.IsFalse(_stock.TryBuy());
            _wallet.Add(Currency.Scrap, 100);
            Assert.IsTrue(_stock.TryBuy());
            Assert.IsTrue(_stock.TryBuy());
            Assert.IsFalse(_stock.TryBuy());
            Assert.AreEqual(2, _stock.Count);
            Assert.AreEqual(50, _wallet.Balance(Currency.Scrap));
        }

        [Test]
        public void UseNeedsAKit()
        {
            Assert.IsFalse(_stock.TryUse());
            _inventory.Medkits = 1;
            Assert.IsTrue(_stock.TryUse());
            Assert.AreEqual(0, _stock.Count);
        }

        [Test]
        public void RestoreClampsToTheMaximum()
        {
            _stock.Restore(9);
            Assert.AreEqual(2, _stock.Count);
        }

        [Test]
        public void SaveWrittenBeforeMedkitsLoadsWithZero()
        {
            const string oldJson =
                "{\"_chapterId\":\"ch1\",\"_checkpointId\":\"cp1\",\"_completed\":[],"
                + "\"_inventory\":{\"_scrap\":5,\"_ember\":2,\"_skills\":[],\"_upgrades\":[]}}";
            Assert.AreEqual(0, StorySaveSerializer.FromJson(oldJson, "ch1").Inventory.Medkits);
        }

        [Test]
        public void MedkitsRoundTripAndProgressRemembersTheSavedCount()
        {
            _inventory.Medkits = 2;
            var progress = new StoryProgress(null);
            progress.Inventory.Medkits = 2;
            var json = StorySaveSerializer.ToJson(progress.ToSave("ch1", "cp1"));
            progress.Inventory.Medkits = 0;
            Assert.AreEqual(2, progress.MedkitsAtSave);
            Assert.AreEqual(2, StorySaveSerializer.FromJson(json, "ch1").Inventory.Medkits);
        }
    }
}

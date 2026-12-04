using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WalletTests
    {
        private StoryInventory _inventory;
        private Wallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _inventory = new StoryInventory();
            _wallet = new Wallet(_inventory);
        }

        [Test]
        public void AddKeepsEachCurrencySeparateInTheInventory()
        {
            _wallet.Add(Currency.Scrap, 5);
            _wallet.Add(Currency.Ember, 3);
            Assert.AreEqual(5, _inventory.Scrap);
            Assert.AreEqual(3, _inventory.Ember);
            Assert.AreEqual(5, _wallet.Balance(Currency.Scrap));
        }

        [Test]
        public void IgnoresNonPositiveAdds()
        {
            _wallet.Add(Currency.Scrap, 0);
            _wallet.Add(Currency.Scrap, -4);
            Assert.AreEqual(0, _wallet.Balance(Currency.Scrap));
        }

        [Test]
        public void SpendNeedsEnoughAndNeverGoesNegative()
        {
            _wallet.Add(Currency.Ember, 10);
            Assert.IsFalse(_wallet.TrySpend(Currency.Ember, 11));
            Assert.AreEqual(10, _wallet.Balance(Currency.Ember));
            Assert.IsTrue(_wallet.TrySpend(Currency.Ember, 10));
            Assert.AreEqual(0, _wallet.Balance(Currency.Ember));
            Assert.IsFalse(_wallet.TrySpend(Currency.Ember, -1));
        }

        [Test]
        public void RaisesChangedWithTheNewBalance()
        {
            var seen = new System.Collections.Generic.List<(Currency, int)>();
            _wallet.Changed += (currency, value) => seen.Add((currency, value));
            _wallet.Add(Currency.Scrap, 4);
            _wallet.TrySpend(Currency.Scrap, 1);
            CollectionAssert.AreEqual(new[] { (Currency.Scrap, 4), (Currency.Scrap, 3) }, seen);
        }
    }
}

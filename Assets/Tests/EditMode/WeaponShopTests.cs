using ALS.Core;
using ALS.Game;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponShopTests
    {
        private StoryDefinitions _defs;
        private StoryInventory _inventory;
        private StoryLedgers _ledgers;

        [SetUp]
        public void SetUp()
        {
            _defs = StoryDataAssets.LoadDefinitions();
            _inventory = new StoryInventory { Scrap = 1000 };
            _ledgers = new StoryLedgers(_defs, _inventory);
            _ledgers.Loadout.SetCapacity(0, 0);
        }

        [Test]
        public void ListedShotgunCanBeBoughtEquippedWithFullAmmoAndOwned()
        {
            var shotgun = _defs.Catalog.Find("shotgun");
            Assert.IsTrue(_ledgers.Shop.TryBuy("shotgun"));
            Assert.AreEqual(1000 - shotgun.ScrapPrice, _ledgers.Wallet.Balance(Currency.Scrap));
            Assert.AreEqual("shotgun", _ledgers.Loadout.HeavyId);
            Assert.AreEqual(shotgun.MagazineSize, _ledgers.Loadout.Magazine);
            Assert.AreEqual(shotgun.MaxReserve, _ledgers.Loadout.Reserve);
            Assert.IsTrue(_inventory.OwnsWeapon("shotgun"));
        }

        [Test]
        public void UnlistedWeaponsCannotBeBoughtUntilTheyHaveBeenFound()
        {
            Assert.IsFalse(_ledgers.Shop.TryBuy("rifle"));
            Assert.AreEqual(1000, _ledgers.Wallet.Balance(Currency.Scrap));
            _inventory.AddWeapon("rifle");
            Assert.IsTrue(_ledgers.Shop.TryBuy("rifle"));
        }

        [Test]
        public void CannotBuyWithoutScrapOrTheWeaponAlreadyHeld()
        {
            _inventory.Scrap = 10;
            Assert.IsFalse(_ledgers.Shop.TryBuy("shotgun"));
            _inventory.Scrap = 1000;
            Assert.IsTrue(_ledgers.Shop.TryBuy("shotgun"));
            Assert.IsFalse(_ledgers.Shop.TryBuy("shotgun"));
            Assert.IsFalse(_ledgers.Shop.TryBuy("unknown"));
        }

        [Test]
        public void BuyingASecondHeavyDropsTheFirstWithItsAmmo()
        {
            _inventory.AddWeapon("rifle");
            _ledgers.Loadout.Equip(new ALS.Weapons.HeavyStack("rifle", 7, 9));
            var dropped = default(ALS.Weapons.HeavyStack);
            _ledgers.Loadout.Displaced += stack => dropped = stack;
            Assert.IsTrue(_ledgers.Shop.TryBuy("shotgun"));
            Assert.AreEqual("rifle", dropped.WeaponId);
            Assert.AreEqual(9, dropped.Reserve);
        }

        [Test]
        public void RefillCostsScrapInProportionToMissingAmmoAndFillsTheWeapon()
        {
            _ledgers.Shop.TryBuy("shotgun");
            var shotgun = _defs.Catalog.Find("shotgun");
            _ledgers.Loadout.SetCapacity(shotgun.MagazineSize, shotgun.MaxReserve);
            Assert.AreEqual(0, _ledgers.Shop.RefillCost());
            Assert.IsFalse(_ledgers.Shop.TryRefill());
            _ledgers.Loadout.TryConsume(shotgun.MagazineSize);
            var cost = _ledgers.Shop.RefillCost();
            Assert.Greater(cost, 0);
            Assert.Less(cost, shotgun.RefillPrice);
            var before = _ledgers.Wallet.Balance(Currency.Scrap);
            Assert.IsTrue(_ledgers.Shop.TryRefill());
            Assert.AreEqual(before - cost, _ledgers.Wallet.Balance(Currency.Scrap));
            Assert.AreEqual(shotgun.MagazineSize, _ledgers.Loadout.Magazine);
        }

        [Test]
        public void RefillWithoutEnoughScrapChangesNothing()
        {
            _ledgers.Shop.TryBuy("shotgun");
            _ledgers.Loadout.SetCapacity(6, 36);
            _ledgers.Loadout.TryConsume(6);
            _inventory.Scrap = 0;
            Assert.IsFalse(_ledgers.Shop.TryRefill());
            Assert.AreEqual(0, _ledgers.Loadout.Magazine);
        }
    }
}

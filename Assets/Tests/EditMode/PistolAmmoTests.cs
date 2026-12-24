using ALS.Core;
using ALS.Game;
using ALS.Progression;
using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class PistolAmmoTests
    {
        private StoryInventory _inventory;
        private WeaponLoadout _loadout;

        [SetUp]
        public void SetUp()
        {
            _inventory = new StoryInventory();
            _loadout = new WeaponLoadout(_inventory);
        }

        [Test]
        public void FreshInventoryInitializesPistolAmmoAndPreservesExistingCounts()
        {
            Assert.AreEqual(-1, _inventory.PistolMagazine);
            Assert.AreEqual(-1, _inventory.PistolReserve);
            _loadout.SetPistolCapacity(15, 75);
            Assert.AreEqual(15, _loadout.Pistol.Magazine);
            Assert.AreEqual(75, _loadout.Pistol.Reserve);
            Assert.AreEqual(15, _loadout.ActiveMagazine);
            Assert.AreEqual(75, _loadout.ActiveReserve);
            Assert.AreEqual(15, _loadout.ActiveMagazineSize);
            Assert.AreEqual(75, _loadout.ActiveMaxReserve);
            _loadout.TryConsumePistol(4);
            _loadout.SetPistolCapacity(15, 90);
            Assert.AreEqual(11, _inventory.PistolMagazine);
            Assert.AreEqual(75, _inventory.PistolReserve);
        }

        [Test]
        public void ConsumingAndReloadingMovesRoundsAndHandlesPartialReserve()
        {
            _loadout.SetPistolCapacity(15, 75);
            Assert.IsTrue(_loadout.TryConsumePistol(15));
            Assert.AreEqual(0, _loadout.Pistol.Magazine);
            Assert.IsTrue(_loadout.Pistol.NeedsReload);
            Assert.IsFalse(_loadout.TryConsumePistol(1));
            _loadout.ReloadPistol();
            Assert.AreEqual(15, _loadout.Pistol.Magazine);
            Assert.AreEqual(60, _loadout.Pistol.Reserve);
            _inventory.PistolMagazine = 0;
            _inventory.PistolReserve = 6;
            _loadout.ReloadPistol();
            Assert.AreEqual(6, _loadout.Pistol.Magazine);
            Assert.AreEqual(0, _loadout.Pistol.Reserve);
            Assert.IsFalse(_loadout.Pistol.NeedsReload);
        }

        [Test]
        public void EmptyPistolAutoSwitchesToLoadedHeavyAndNotifies()
        {
            _loadout.SetPistolCapacity(15, 75);
            _loadout.SetCapacity(30, 90);
            _loadout.Equip(new HeavyStack("rifle", 10, 40));
            _loadout.Toggle();
            Assert.AreEqual(LoadoutSlot.Pistol, _loadout.ActiveSlot);
            _inventory.PistolMagazine = 1;
            _inventory.PistolReserve = 0;
            var changes = 0;
            _loadout.ActiveChanged += () => changes++;
            Assert.IsTrue(_loadout.TryConsumePistol(1));
            Assert.IsTrue(_loadout.Pistol.IsEmpty);
            Assert.AreEqual(LoadoutSlot.Heavy, _loadout.ActiveSlot);
            Assert.AreEqual(1, changes);
            Assert.AreEqual(10, _loadout.ActiveMagazine);
            Assert.AreEqual(40, _loadout.ActiveReserve);
            Assert.AreEqual(30, _loadout.ActiveMagazineSize);
            Assert.AreEqual(90, _loadout.ActiveMaxReserve);
        }

        [Test]
        public void AddAmmoSharePrioritizesActiveWeaponAndFallsBackToOtherSlot()
        {
            _loadout.SetPistolCapacity(15, 75);
            _loadout.SetCapacity(30, 120);
            _loadout.Equip(new HeavyStack("rifle", 30, 60));
            _inventory.PistolReserve = 20;
            Assert.IsTrue(_loadout.AddAmmoShare(0.25f));
            Assert.AreEqual(90, _loadout.Reserve);
            Assert.AreEqual(20, _loadout.Pistol.Reserve);
            _inventory.HeavyReserve = 120;
            Assert.IsTrue(_loadout.AddAmmoShare(0.2f));
            Assert.AreEqual(35, _loadout.Pistol.Reserve);
            _loadout.Toggle();
            _inventory.HeavyReserve = 60;
            Assert.IsTrue(_loadout.AddAmmoShare(0.2f));
            Assert.AreEqual(50, _loadout.Pistol.Reserve);
            Assert.AreEqual(60, _loadout.Reserve);
            _inventory.PistolReserve = 75;
            Assert.IsTrue(_loadout.AddAmmoShare(0.25f));
            Assert.AreEqual(90, _loadout.Reserve);
        }

        [Test]
        public void PistolRefillCostsScrapAndRestoresFullAmmoAtWorkbench()
        {
            var defs = StoryDataAssets.LoadDefinitions();
            var inventory = new StoryInventory { Scrap = 500 };
            var ledgers = new StoryLedgers(defs, inventory);
            ledgers.Loadout.SetPistolCapacity(defs.Catalog.PistolMagazineSize, defs.Catalog.PistolMaxReserve);
            Assert.AreEqual(0, ledgers.Shop.RefillCost(WeaponIds.Pistol));
            Assert.IsFalse(ledgers.Shop.TryRefill(WeaponIds.Pistol));
            ledgers.Loadout.TryConsumePistol(defs.Catalog.PistolMagazineSize);
            var cost = ledgers.Shop.RefillCost(WeaponIds.Pistol);
            Assert.Greater(cost, 0);
            Assert.Less(cost, defs.Catalog.PistolRefillPrice);
            Assert.IsTrue(ledgers.Shop.TryRefill(WeaponIds.Pistol));
            Assert.AreEqual(500 - cost, ledgers.Wallet.Balance(Currency.Scrap));
            Assert.AreEqual(defs.Catalog.PistolMagazineSize, inventory.PistolMagazine);
            Assert.AreEqual(defs.Catalog.PistolMaxReserve, inventory.PistolReserve);
            var description = WeaponInfo.Describe(defs, ledgers, WeaponIds.Pistol);
            Assert.IsTrue(description.Contains("EQUIPPED"));
            Assert.IsFalse(description.Contains("UNLIMITED"));
        }

        [TestCase(0, 0, 8, 28)]
        [TestCase(3, 1, 8, 28)]
        [TestCase(8, 40, 8, 40)]
        public void SecuringTopsUpToHalfAndNeverTakesRounds(int magazine, int reserve, int expected, int kept)
        {
            _loadout.SetPistolCapacity(8, 64);
            _inventory.PistolMagazine = magazine;
            _inventory.PistolReserve = reserve;
            _loadout.Pistol.Secure(0.5f);
            Assert.AreEqual(expected, _loadout.Pistol.Magazine);
            Assert.AreEqual(kept, _loadout.Pistol.Reserve);
        }

        [Test]
        public void AmmoChangedFiresOnlyWhenThePistolRoundsChange()
        {
            var changes = 0;
            _loadout.SetPistolCapacity(8, 64);
            _loadout.AmmoChanged += () => changes++;
            _loadout.SetPistolCapacity(8, 64);
            _loadout.ReloadPistol();
            _loadout.Pistol.Secure(0.5f);
            Assert.AreEqual(0, changes);
            _loadout.TryConsumePistol(3);
            _loadout.ReloadPistol();
            Assert.AreEqual(2, changes);
        }
    }
}

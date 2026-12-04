using ALS.Core;
using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponLoadoutTests
    {
        private StoryInventory _inventory;
        private WeaponLoadout _loadout;

        [SetUp]
        public void SetUp()
        {
            _inventory = new StoryInventory();
            _loadout = new WeaponLoadout(_inventory);
            _loadout.SetCapacity(30, 120);
        }

        [Test]
        public void StartsOnThePistolWithNoHeavyAndCannotSwap()
        {
            Assert.AreEqual(LoadoutSlot.Pistol, _loadout.ActiveSlot);
            Assert.AreEqual(WeaponIds.Pistol, _loadout.ActiveWeaponId);
            Assert.IsFalse(_loadout.Toggle());
        }

        [Test]
        public void EquippingTheFirstHeavySelectsItAndOwnsIt()
        {
            _loadout.Equip(new HeavyStack("rifle", 30, 90));
            Assert.AreEqual(LoadoutSlot.Heavy, _loadout.ActiveSlot);
            Assert.AreEqual("rifle", _loadout.ActiveWeaponId);
            Assert.IsTrue(_inventory.OwnsWeapon("rifle"));
            Assert.AreEqual(90, _loadout.Reserve);
        }

        [Test]
        public void SwappingDropsTheOldHeavyWithItsAmmo()
        {
            _loadout.Equip(new HeavyStack("rifle", 12, 77));
            var dropped = default(HeavyStack);
            _loadout.Displaced += stack => dropped = stack;
            _loadout.Equip(new HeavyStack("shotgun", 6, 30));
            Assert.AreEqual("rifle", dropped.WeaponId);
            Assert.AreEqual(12, dropped.Magazine);
            Assert.AreEqual(77, dropped.Reserve);
            Assert.AreEqual("shotgun", _loadout.HeavyId);
            Assert.AreEqual(6, _loadout.Magazine);
        }

        [Test]
        public void PickingUpTheSameWeaponAddsAmmoCappedAtTheMaximumReserve()
        {
            _loadout.Equip(new HeavyStack("rifle", 30, 100));
            var wasDropped = false;
            _loadout.Displaced += _ => wasDropped = true;
            _loadout.Equip(new HeavyStack("rifle", 30, 60));
            Assert.IsFalse(wasDropped);
            Assert.AreEqual(120, _loadout.Reserve);
            Assert.AreEqual(30, _loadout.Magazine);
        }

        [Test]
        public void ToggleSwitchesBetweenSlotsAndRefusesAnEmptyHeavy()
        {
            _loadout.Equip(new HeavyStack("rifle", 1, 0));
            Assert.IsTrue(_loadout.Toggle());
            Assert.AreEqual(LoadoutSlot.Pistol, _loadout.ActiveSlot);
            Assert.IsTrue(_loadout.Toggle());
            Assert.IsTrue(_loadout.TryConsume(1));
            Assert.IsFalse(_loadout.Toggle());
        }

        [Test]
        public void EmptyHeavyAutoSwitchesToThePistol()
        {
            _loadout.Equip(new HeavyStack("rifle", 1, 0));
            var changes = 0;
            _loadout.ActiveChanged += () => changes++;
            Assert.IsTrue(_loadout.TryConsume(1));
            Assert.IsTrue(_loadout.IsEmpty);
            Assert.AreEqual(LoadoutSlot.Pistol, _loadout.ActiveSlot);
            Assert.AreEqual(1, changes);
            Assert.IsTrue(_loadout.HasHeavy);
        }

        [Test]
        public void EmptyMagazineWithReserveKeepsTheHeavyAndReloads()
        {
            _loadout.Equip(new HeavyStack("rifle", 1, 50));
            _loadout.TryConsume(1);
            Assert.AreEqual(LoadoutSlot.Heavy, _loadout.ActiveSlot);
            Assert.IsFalse(_loadout.TryConsume(1));
            Assert.IsTrue(_loadout.NeedsReload);
            _loadout.Reload();
            Assert.AreEqual(30, _loadout.Magazine);
            Assert.AreEqual(20, _loadout.Reserve);
        }

        [Test]
        public void ReloadMovesOnlyWhatTheReserveHolds()
        {
            _loadout.Equip(new HeavyStack("rifle", 0, 10));
            _loadout.Reload();
            Assert.AreEqual(10, _loadout.Magazine);
            Assert.AreEqual(0, _loadout.Reserve);
        }

        [Test]
        public void AmmoShareAddsAShareOfTheMaxReserveAndRefusesWhenFullOrWithoutAHeavy()
        {
            Assert.IsFalse(_loadout.AddAmmoShare(0.25f));
            _loadout.Equip(new HeavyStack("rifle", 30, 0));
            Assert.IsTrue(_loadout.AddAmmoShare(0.25f));
            Assert.AreEqual(30, _loadout.Reserve);
            Assert.IsTrue(_loadout.AddAmmoShare(1f));
            Assert.AreEqual(120, _loadout.Reserve);
            Assert.IsFalse(_loadout.AddAmmoShare(0.25f));
            Assert.IsFalse(_loadout.AddAmmoShare(0f));
        }

        [Test]
        public void RefillFillsMagazineAndReserveOnlyWhenSomethingIsMissing()
        {
            _loadout.Equip(new HeavyStack("rifle", 3, 20));
            Assert.AreEqual(127, _loadout.MissingRounds);
            Assert.IsTrue(_loadout.Refill());
            Assert.AreEqual(30, _loadout.Magazine);
            Assert.AreEqual(120, _loadout.Reserve);
            Assert.IsFalse(_loadout.Refill());
        }

        [Test]
        public void AmmoIsPersistedInTheInventory()
        {
            _loadout.Equip(new HeavyStack("rifle", 30, 40));
            _loadout.TryConsume(2);
            Assert.AreEqual("rifle", _inventory.HeavyId);
            Assert.AreEqual(28, _inventory.HeavyMagazine);
            Assert.AreEqual(40, _inventory.HeavyReserve);
        }
    }
}

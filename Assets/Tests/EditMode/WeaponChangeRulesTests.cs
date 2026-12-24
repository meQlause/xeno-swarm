using ALS.Core;
using ALS.Game;
using ALS.UI;
using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponChangeRulesTests
    {
        private const string Rifle = "rifle";
        private const string Flamer = "flamer";

        [Test]
        public void SwapTellsWhetherAReloadWasCutShort()
        {
            var loadout = CreateLoadout();
            var before = new WeaponGrip(loadout, false);
            var reloading = new WeaponGrip(loadout, true);
            loadout.Toggle();
            Assert.AreEqual(WeaponChangeKind.Swapped, WeaponChangeRules.Resolve(before, loadout));
            Assert.AreEqual(WeaponChangeKind.ReloadStopped, WeaponChangeRules.Resolve(reloading, loadout));
        }

        [Test]
        public void PickingUpAnotherWeaponIsNew()
        {
            var loadout = CreateLoadout();
            var before = new WeaponGrip(loadout, true);
            loadout.Equip(new HeavyStack(Flamer, 10, 20));
            Assert.AreEqual(WeaponChangeKind.NewWeapon, WeaponChangeRules.Resolve(before, loadout));
        }

        [Test]
        public void EmptyingEitherWeaponIsOutOfAmmo()
        {
            var loadout = CreateLoadout();
            var withRifle = new WeaponGrip(loadout, false);
            loadout.TryConsume(loadout.Magazine);
            loadout.Reload();
            loadout.TryConsume(loadout.Magazine);
            Assert.IsFalse(loadout.IsHeavyActive);
            Assert.AreEqual(WeaponChangeKind.OutOfAmmo, WeaponChangeRules.Resolve(withRifle, loadout));
            loadout.Refill();
            var withPistol = new WeaponGrip(loadout, false);
            loadout.TryConsumePistol(loadout.Pistol.Magazine);
            loadout.ReloadPistol();
            loadout.TryConsumePistol(loadout.Pistol.Magazine);
            Assert.IsTrue(loadout.IsHeavyActive);
            Assert.AreEqual(WeaponChangeKind.OutOfAmmo, WeaponChangeRules.Resolve(withPistol, loadout));
        }

        [Test]
        public void LosingTheWeaponOnANewRunStaysQuiet()
        {
            var loadout = CreateLoadout();
            var before = new WeaponGrip(loadout, false);
            Assert.AreEqual(WeaponChangeKind.None, WeaponChangeRules.Resolve(before, loadout));
            loadout.Clear();
            Assert.AreEqual(WeaponChangeKind.None, WeaponChangeRules.Resolve(before, loadout));
        }

        private static WeaponLoadout CreateLoadout()
        {
            var loadout = new WeaponLoadout(new StoryInventory());
            loadout.SetPistolCapacity(12, 12);
            loadout.SetCapacity(30, 30);
            loadout.Equip(new HeavyStack(Rifle, 30, 30));
            return loadout;
        }
    }
}

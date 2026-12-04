using ALS.Combat;
using ALS.Core;
using ALS.Game;
using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponStatsTests
    {
        private StoryDefinitions _defs;
        private StoryLedgers _ledgers;
        private StatModifiers _stats;

        [SetUp]
        public void SetUp()
        {
            _defs = StoryDataAssets.LoadDefinitions();
            _ledgers = new StoryLedgers(_defs, new StoryInventory { Scrap = 100000 });
            _stats = new StatModifiers();
            var story = new StoryStats(_defs, _ledgers, _stats, new Health(100));
            _ledgers.Upgrades.Changed += story.Apply;
            _ledgers.Loadout.ActiveChanged += story.Apply;
            story.Apply();
        }

        [Test]
        public void ATrackOnlyAppliesWhileItsWeaponIsTheActiveOne()
        {
            _ledgers.Loadout.Equip(new HeavyStack("rifle", 30, 100));
            _ledgers.Loadout.Toggle();
            _ledgers.Upgrades.TryBuy("rifle.damage");
            _ledgers.Upgrades.TryBuy("pistol.damage");
            Assert.AreEqual(0.15f, _stats.DamageBonus, 0.0001f);
            _ledgers.Loadout.Toggle();
            Assert.AreEqual(0.15f, _stats.DamageBonus, 0.0001f);
            Assert.AreEqual(LoadoutSlot.Heavy, _ledgers.Loadout.ActiveSlot);
            _ledgers.Loadout.Toggle();
            Assert.AreEqual(LoadoutSlot.Pistol, _ledgers.Loadout.ActiveSlot);
            Assert.AreEqual(0.15f, _stats.DamageBonus, 0.0001f);
        }

        [Test]
        public void PistolTiersDoNotLeakIntoTheHeavyWeapon()
        {
            _ledgers.Upgrades.TryBuy("pistol.damage");
            _ledgers.Upgrades.TryBuy("pistol.heat");
            _ledgers.Loadout.Equip(new HeavyStack("shotgun", 6, 30));
            Assert.AreEqual(0f, _stats.DamageBonus, 0.0001f);
            Assert.AreEqual(0f, _stats.HeatReduction, 0.0001f);
            _ledgers.Loadout.Toggle();
            Assert.AreEqual(0.15f, _stats.DamageBonus, 0.0001f);
            Assert.AreEqual(0.1f, _stats.HeatReduction, 0.0001f);
        }

        [Test]
        public void AmmoCapacityRaisesTheHeldHeavyReserveEvenWhileThePistolIsActive()
        {
            var rifle = _defs.Catalog.Find("rifle");
            _ledgers.Loadout.Equip(new HeavyStack("rifle", rifle.MagazineSize, 0));
            Assert.AreEqual(rifle.MaxReserve, _ledgers.Loadout.MaxReserve);
            _ledgers.Loadout.Toggle();
            _ledgers.Upgrades.TryBuy("rifle.ammo");
            _ledgers.Upgrades.TryBuy("rifle.ammo");
            Assert.AreEqual(LoadoutSlot.Pistol, _ledgers.Loadout.ActiveSlot);
            Assert.AreEqual((int)(rifle.MaxReserve * 1.5f), _ledgers.Loadout.MaxReserve);
        }

        [Test]
        public void SignatureUnlocksOnlyAfterAllNineTiersOfThatWeapon()
        {
            var tracks = new[] { "rifle.damage", "rifle.fire_rate", "rifle.ammo" };
            Assert.IsFalse(WeaponInfo.IsSignatureUnlocked(_defs, _ledgers, "rifle"));
            for (var tier = 0; tier < 3; tier++)
            {
                foreach (var track in tracks)
                {
                    Assert.IsFalse(WeaponInfo.IsSignatureUnlocked(_defs, _ledgers, "rifle"));
                    _ledgers.Upgrades.TryBuy(track);
                }
            }

            Assert.IsTrue(WeaponInfo.IsSignatureUnlocked(_defs, _ledgers, "rifle"));
            Assert.IsFalse(WeaponInfo.IsSignatureUnlocked(_defs, _ledgers, "shotgun"));
        }

        [Test]
        public void TrackScopeMatchesTheActiveWeaponAndAmmoCapacityOfTheHeavy()
        {
            Assert.IsTrue(TrackScope.Applies("rifle", UpgradeEffect.Damage, "rifle", "rifle"));
            Assert.IsFalse(TrackScope.Applies("rifle", UpgradeEffect.Damage, "pistol", "rifle"));
            Assert.IsTrue(TrackScope.Applies("rifle", UpgradeEffect.AmmoCapacity, "pistol", "rifle"));
            Assert.IsFalse(TrackScope.Applies("shotgun", UpgradeEffect.AmmoCapacity, "pistol", "rifle"));
        }
    }
}

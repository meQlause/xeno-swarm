using System.Linq;
using ALS.Core;
using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponDataTests
    {
        private static readonly string[] _heavyIds =
        {
            "rifle",
            "shotgun",
            "launcher",
            "railgun",
            "flamer",
            "arcgun",
            "cryo",
            "sawlauncher",
            "minigun",
            "minelayer",
            "blackhole",
            "drone",
        };

        [Test]
        public void CatalogHoldsTheFiveHeavyWeaponsWithTheirBoltData()
        {
            var catalog = StoryDataAssets.LoadCatalog();
            CollectionAssert.AreEquivalent(_heavyIds, catalog.Heavies.Select(heavy => heavy.WeaponId));
            foreach (var heavy in catalog.Heavies)
            {
                Assert.IsNotNull(heavy.Bolt, heavy.WeaponId);
                Assert.Greater(heavy.MagazineSize, 0, heavy.WeaponId);
                Assert.Greater(heavy.MaxReserve, heavy.MagazineSize, heavy.WeaponId);
                Assert.Greater(heavy.ScrapPrice, 0, heavy.WeaponId);
            }
        }

        [Test]
        public void EveryWeaponHasThreeTracksOfThreeTiersAndAUniqueTrackId()
        {
            var tracks = StoryDataAssets.LoadTracks();
            Assert.AreEqual(tracks.Length, tracks.Select(track => track.TrackId).Distinct().Count());
            foreach (var weaponId in _heavyIds.Append(WeaponIds.Pistol))
            {
                var own = tracks.Where(track => track.WeaponId == weaponId).ToArray();
                Assert.AreEqual(3, own.Length, weaponId);
                Assert.IsTrue(own.All(track => track.TierCount == 3), weaponId);
            }
        }

        [Test]
        public void HeavyTracksAreDamageFireRateAndAmmoCapacityAndThePistolHasHeatSink()
        {
            var tracks = StoryDataAssets.LoadTracks();
            foreach (var weaponId in _heavyIds)
            {
                var effects = tracks.Where(track => track.WeaponId == weaponId).Select(track => track.Effect);
                CollectionAssert.AreEquivalent(
                    new[] { UpgradeEffect.Damage, UpgradeEffect.FireRate, UpgradeEffect.AmmoCapacity },
                    effects
                );
            }

            var pistol = tracks.Where(track => track.WeaponId == WeaponIds.Pistol).Select(track => track.Effect);
            CollectionAssert.AreEquivalent(
                new[] { UpgradeEffect.Damage, UpgradeEffect.FireRate, UpgradeEffect.HeatReduction },
                pistol
            );
        }

        [Test]
        public void EveryWeaponHasADistinctSignatureMod()
        {
            var catalog = StoryDataAssets.LoadCatalog();
            var mods = catalog.Heavies.Select(heavy => heavy.Signature.Mod).Append(catalog.PistolSignature.Mod);
            Assert.AreEqual(13, mods.Distinct().Count());
            Assert.IsFalse(mods.Contains(SignatureMod.None));
            Assert.AreEqual(SignatureMod.ChargedShot, catalog.PistolSignature.Mod);
        }

        [Test]
        public void EachHeavyHasItsOwnFiringBehaviour()
        {
            var catalog = StoryDataAssets.LoadCatalog();
            Assert.Greater(catalog.Find("shotgun").Pellets, 1);
            Assert.IsTrue(catalog.Find("shotgun").Bolt.AlwaysStagger);
            Assert.AreEqual(FireStyle.Lob, catalog.Find("launcher").Style);
            Assert.AreEqual(FireStyle.Cone, catalog.Find("flamer").Style);
            Assert.IsTrue(catalog.Find("railgun").IsCharged);
            Assert.Greater(catalog.Find("railgun").Bolt.BasePierce, 10);
            Assert.IsTrue(catalog.Find("railgun").Bolt.PiercesEnemiesOnly);
            Assert.IsFalse(catalog.Find("rifle").IsCharged);
        }

        [Test]
        public void OnlyTheShotgunIsStockedAtTheWorkbenchInChapterOne()
        {
            var catalog = StoryDataAssets.LoadCatalog();
            CollectionAssert.AreEqual(
                new[] { "shotgun" },
                catalog.Heavies.Where(h => h.IsListedInShop).Select(h => h.WeaponId)
            );
        }

        [Test]
        public void AmmoCapacityTierCostsAreCheaperThanDamageTiers()
        {
            var tracks = StoryDataAssets.LoadTracks();
            var damage = tracks.Single(track => track.TrackId == "rifle.damage").ToDef().Costs;
            var ammo = tracks.Single(track => track.TrackId == "rifle.ammo").ToDef().Costs;
            CollectionAssert.AreEqual(new[] { 40, 80, 140 }, damage);
            CollectionAssert.AreEqual(new[] { 30, 60, 105 }, ammo);
        }
    }
}

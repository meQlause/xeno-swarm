using ALS.Core;
using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponSaveTests
    {
        private const string LegacyJson =
            "{\"_chapterId\":\"ch1\",\"_checkpointId\":\"cp1\",\"_completed\":[],\"_inventory\":{\"_scrap\":50,"
            + "\"_ember\":0,\"_skills\":[],\"_upgrades\":[\"damage\",\"damage\",\"fire_rate\",\"heat\"]}}";

        [Test]
        public void LegacyGlobalTiersMigrateOntoThePistol()
        {
            var save = StorySaveSerializer.FromJson(LegacyJson, "ch1");
            var progress = new StoryProgress(save);
            CollectionAssert.AreEqual(
                new[] { "pistol.damage", "pistol.damage", "pistol.fire_rate", "pistol.heat" },
                progress.Inventory.Upgrades
            );
        }

        [Test]
        public void MigratedTiersAreBoughtTiersOfThePistolTracksAndApplyToItsStats()
        {
            var progress = new StoryProgress(StorySaveSerializer.FromJson(LegacyJson, "ch1"));
            var defs = StoryDataAssets.LoadDefinitions();
            var ledgers = new StoryLedgers(defs, progress.Inventory);
            var stats = new StatModifiers();
            new StoryStats(defs, ledgers, stats, new ALS.Combat.Health(100)).Apply();
            Assert.AreEqual(2, ledgers.Upgrades.Tier("pistol.damage"));
            Assert.AreEqual(1, ledgers.Upgrades.Tier("pistol.fire_rate"));
            Assert.AreEqual(0.3f, stats.DamageBonus, 0.0001f);
            Assert.AreEqual(0.1f, stats.HeatReduction, 0.0001f);
        }

        [Test]
        public void MigrationIsIdempotent()
        {
            var inventory = new StoryInventory();
            inventory.Upgrades.Add("damage");
            UpgradeIdMigration.Apply(inventory);
            UpgradeIdMigration.Apply(inventory);
            CollectionAssert.AreEqual(new[] { "pistol.damage" }, inventory.Upgrades);
        }

        [Test]
        public void SaveWithoutWeaponFieldsLoadsWithOnlyThePistol()
        {
            var inventory = StorySaveSerializer.FromJson(LegacyJson, "ch1").Inventory;
            Assert.AreEqual(string.Empty, inventory.HeavyId);
            Assert.AreEqual(0, inventory.HeavyMagazine);
            Assert.AreEqual(0, inventory.Weapons.Count);
            Assert.IsTrue(inventory.OwnsWeapon(WeaponIds.Pistol));
            Assert.IsFalse(inventory.OwnsWeapon("rifle"));
        }

        [Test]
        public void OwnedWeaponsAndTheHeavyWithItsAmmoSurviveTheRoundTrip()
        {
            var inventory = new StoryInventory
            {
                HeavyId = "shotgun",
                HeavyMagazine = 4,
                HeavyReserve = 21,
            };
            inventory.AddWeapon("rifle");
            inventory.AddWeapon("rifle");
            inventory.AddWeapon("shotgun");
            var json = StorySaveSerializer.ToJson(new StorySave("ch1", "cp1", new string[0], inventory));
            var loaded = StorySaveSerializer.FromJson(json, "ch1").Inventory;
            CollectionAssert.AreEqual(new[] { "rifle", "shotgun" }, loaded.Weapons);
            Assert.AreEqual("shotgun", loaded.HeavyId);
            Assert.AreEqual(4, loaded.HeavyMagazine);
            Assert.AreEqual(21, loaded.HeavyReserve);
        }
    }
}

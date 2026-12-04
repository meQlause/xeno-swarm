using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StoryInventoryTests
    {
        [Test]
        public void RoundTripKeepsCurrenciesSkillsAndUpgrades()
        {
            var inventory = new StoryInventory { Scrap = 42, Ember = 7 };
            inventory.Skills.Add("quick_step");
            inventory.Upgrades.Add("damage");
            inventory.Upgrades.Add("damage");
            var json = StorySaveSerializer.ToJson(new StorySave("ch1", "cp1", new[] { "z1" }, inventory));
            var loaded = StorySaveSerializer.FromJson(json, "ch1").Inventory;
            Assert.AreEqual(42, loaded.Scrap);
            Assert.AreEqual(7, loaded.Ember);
            CollectionAssert.AreEqual(new[] { "quick_step" }, loaded.Skills);
            CollectionAssert.AreEqual(new[] { "damage", "damage" }, loaded.Upgrades);
        }

        [Test]
        public void EquippedActiveSkillSurvivesTheRoundTrip()
        {
            var inventory = new StoryInventory { ActiveSkill = ActiveKind.Echo };
            var json = StorySaveSerializer.ToJson(new StorySave("ch1", "cp1", new string[0], inventory));
            Assert.AreEqual(ActiveKind.Echo, StorySaveSerializer.FromJson(json, "ch1").Inventory.ActiveSkill);
        }

        [Test]
        public void SaveWrittenBeforeTheActiveSkillExistedLoadsWithNone()
        {
            const string oldJson =
                "{\"_chapterId\":\"ch1\",\"_checkpointId\":\"cp1\",\"_completed\":[],"
                + "\"_inventory\":{\"_scrap\":5,\"_ember\":2,\"_skills\":[\"echo\"],\"_upgrades\":[]}}";
            var loaded = StorySaveSerializer.FromJson(oldJson, "ch1").Inventory;
            Assert.AreEqual(ActiveKind.None, loaded.ActiveSkill);
            Assert.AreEqual(5, loaded.Scrap);
        }

        [Test]
        public void OldSaveWithoutInventoryLoadsWithEmptyInventory()
        {
            const string oldJson = "{\"_chapterId\":\"ch1\",\"_checkpointId\":\"cp2\",\"_completed\":[\"z1\"]}";
            var loaded = StorySaveSerializer.FromJson(oldJson, "ch1");
            Assert.AreEqual("cp2", loaded.CheckpointId);
            Assert.AreEqual(0, loaded.Inventory.Scrap);
            Assert.AreEqual(0, loaded.Inventory.Ember);
            Assert.AreEqual(0, loaded.Inventory.Skills.Count);
            Assert.AreEqual(0, loaded.Inventory.Upgrades.Count);
        }

        [Test]
        public void ProgressCarriesItsInventoryIntoTheSave()
        {
            var progress = new StoryProgress(null);
            progress.Inventory.Ember = 9;
            var save = progress.ToSave("ch1", "cp1");
            Assert.AreEqual(9, save.Inventory.Ember);
            Assert.AreEqual(9, new StoryProgress(save).Inventory.Ember);
        }
    }
}

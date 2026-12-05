using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WorldKeysTests
    {
        [Test]
        public void BlankIdGivesNoKeySoDropsAreNeverSaved()
        {
            Assert.AreEqual(string.Empty, WorldKeys.KeyFor(WorldKeys.Barrel, string.Empty));
            Assert.AreEqual(string.Empty, WorldKeys.KeyFor(WorldKeys.Ammo, null));
        }

        [Test]
        public void BarrelAndAmmoKeysDoNotCollide()
        {
            Assert.AreNotEqual(WorldKeys.KeyFor(WorldKeys.Barrel, "a1"), WorldKeys.KeyFor(WorldKeys.Ammo, "a1"));
        }

        [Test]
        public void SavedKeysSurviveTheSaveFile()
        {
            var progress = new StoryProgress(null);
            progress.Complete(WorldKeys.KeyFor(WorldKeys.Barrel, "barrel_A1_00"));
            progress.Complete(WorldKeys.KeyFor(WorldKeys.Ammo, "ammo_A2_00"));
            var json = StorySaveSerializer.ToJson(progress.ToSave("ch1", "cp1"));
            var loaded = new StoryProgress(StorySaveSerializer.FromJson(json, "ch1"));
            Assert.IsTrue(loaded.IsCompleted(WorldKeys.KeyFor(WorldKeys.Barrel, "barrel_A1_00")));
            Assert.IsTrue(loaded.IsCompleted(WorldKeys.KeyFor(WorldKeys.Ammo, "ammo_A2_00")));
            Assert.IsFalse(loaded.IsCompleted(WorldKeys.KeyFor(WorldKeys.Barrel, "barrel_A1_01")));
        }
    }
}

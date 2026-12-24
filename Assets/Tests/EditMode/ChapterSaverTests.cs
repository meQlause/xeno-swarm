using System;
using System.IO;
using ALS.Core;
using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ChapterSaverTests
    {
        private const string FolderKey = "ALS_STORY_SAVE_DIRECTORY";
        private const string FileName = "chapter_saver_test.json";
        private static readonly string[] _checkpoints = { "CP0", "CP1" };
        private string _folder;
        private string _previous;

        [SetUp]
        public void SetUp()
        {
            _previous = Environment.GetEnvironmentVariable(FolderKey);
            _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Environment.SetEnvironmentVariable(FolderKey, _folder);
        }

        [TearDown]
        public void TearDown()
        {
            Environment.SetEnvironmentVariable(FolderKey, _previous);
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        [Test]
        public void AMilestoneIsWrittenOnTheNextTickAndKeepsTheCheckpoint()
        {
            var saver = Open("ch4");
            Assert.IsTrue(saver.IsNewGame);
            saver.Track.TryReach("CP1");
            saver.SaveCheckpoint();
            saver.Progress.Complete("E14");
            Assert.IsFalse(Open("ch4").Progress.IsCompleted("E14"));
            saver.Tick();
            var loaded = Open("ch4");
            Assert.IsFalse(loaded.IsNewGame);
            Assert.IsTrue(loaded.Progress.IsCompleted("E14"));
            Assert.AreEqual("CP1", loaded.Track.Current);
        }

        [Test]
        public void SmallLootWaitsForTheNextFullSave()
        {
            var saver = Open("ch4");
            saver.SaveCheckpoint();
            saver.Progress.Complete("brk:crate_1");
            saver.Tick();
            Assert.IsFalse(Open("ch4").Progress.IsCompleted("brk:crate_1"));
            saver.Autosave();
            Assert.IsTrue(Open("ch4").Progress.IsCompleted("brk:crate_1"));
        }

        [Test]
        public void AnAutosaveKeepsTheMedkitsOfTheCheckpoint()
        {
            var saver = Open("ch4");
            saver.Progress.Inventory.Medkits = 2;
            saver.SaveCheckpoint();
            saver.Progress.Inventory.Medkits = 0;
            saver.Autosave();
            Assert.AreEqual(2, saver.Progress.MedkitsAtSave);
            Assert.AreEqual(0, saver.Progress.Inventory.Medkits);
            Assert.AreEqual(2, Open("ch4").Progress.Inventory.Medkits);
        }

        [Test]
        public void NothingOverwritesTheNextChapterAfterLeaving()
        {
            var saver = Open("ch4");
            saver.Progress.Inventory.Medkits = 1;
            saver.Leave("ch5");
            saver.Autosave();
            Assert.IsTrue(Open("ch4").IsNewGame);
            Assert.IsFalse(Open("ch5").IsNewGame);
            Assert.AreEqual(1, Open("ch5").Progress.Inventory.Medkits);
        }

        private static ChapterSaver Open(string chapterId)
        {
            return new ChapterSaver(new StorySaveFile(FileName), chapterId, _checkpoints);
        }
    }
}

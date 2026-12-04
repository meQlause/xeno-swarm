using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StorySaveTests
    {
        [Test]
        public void RoundTripKeepsEveryField()
        {
            var save = new StorySave("ch1", "cp2", new[] { "z1", "z3" });
            var loaded = StorySaveSerializer.FromJson(StorySaveSerializer.ToJson(save), "ch1");
            Assert.AreEqual("cp2", loaded.CheckpointId);
            CollectionAssert.AreEqual(new[] { "z1", "z3" }, loaded.Completed);
        }

        [Test]
        public void OtherChapterOrBrokenJsonLoadsNothing()
        {
            var json = StorySaveSerializer.ToJson(new StorySave("ch1", "cp1", new string[0]));
            Assert.IsNull(StorySaveSerializer.FromJson(json, "ch2"));
            Assert.IsNull(StorySaveSerializer.FromJson("{broken", "ch1"));
            Assert.IsNull(StorySaveSerializer.FromJson(string.Empty, "ch1"));
        }

        [Test]
        public void ProgressKeepsCompletedAndForgetsTheRest()
        {
            var progress = new StoryProgress(new StorySave("ch1", "cp1", new[] { "z1" }));
            progress.Complete("z2");
            Assert.IsTrue(progress.IsCompleted("z1"));
            Assert.IsTrue(progress.IsCompleted("z2"));
            Assert.IsFalse(progress.IsCompleted("z3"));
        }

        [Test]
        public void ProgressWithoutSaveStartsEmptyAndSavesWhatWasCompleted()
        {
            var progress = new StoryProgress(null);
            progress.Complete("z1");
            var save = progress.ToSave("ch1", "cp1");
            CollectionAssert.AreEqual(new[] { "z1" }, save.Completed);
        }

        [Test]
        public void TrackKeepsTheFurthestCheckpointAndReachesEachOnce()
        {
            var track = new CheckpointTrack(new[] { "cp1", "cp2", "cp3" });
            Assert.IsNull(track.Current);
            Assert.IsTrue(track.TryReach("cp2"));
            Assert.IsFalse(track.TryReach("cp2"));
            Assert.IsTrue(track.TryReach("cp1"));
            Assert.AreEqual("cp2", track.Current);
            Assert.IsFalse(track.TryReach("unknown"));
        }

        [Test]
        public void TrackRestoreMarksEarlierCheckpointsReached()
        {
            var track = new CheckpointTrack(new[] { "cp1", "cp2", "cp3" });
            track.Restore("cp2");
            Assert.AreEqual("cp2", track.Current);
            Assert.IsFalse(track.TryReach("cp1"));
            Assert.IsTrue(track.TryReach("cp3"));
            Assert.AreEqual("cp3", track.Current);
        }
    }
}

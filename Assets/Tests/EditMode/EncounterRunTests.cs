using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class EncounterRunTests
    {
        [Test]
        public void FirstAdvanceSpawnsOneImmediately()
        {
            var run = new EncounterRun(5, 1f);
            Assert.AreEqual(1, run.Advance(0f));
        }

        [Test]
        public void SpawnsOnePerIntervalAfterTheFirst()
        {
            var run = new EncounterRun(5, 1f);
            run.Advance(0f);
            Assert.AreEqual(0, run.Advance(0.5f));
            Assert.AreEqual(1, run.Advance(0.5f));
        }

        [Test]
        public void LongFrameSpawnsSeveralButNeverMoreThanCount()
        {
            var run = new EncounterRun(3, 1f);
            Assert.AreEqual(3, run.Advance(10f));
            Assert.IsTrue(run.IsDone);
            Assert.AreEqual(0, run.Advance(10f));
            Assert.AreEqual(3, run.Spawned);
        }

        [Test]
        public void ClearedOnlyWhenAllSpawnedAndNoneAlive()
        {
            var run = new EncounterRun(2, 1f);
            Assert.IsFalse(run.IsCleared(0));
            run.Advance(10f);
            Assert.IsFalse(run.IsCleared(1));
            Assert.IsTrue(run.IsCleared(0));
        }
    }
}

using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class PendingLevelUpsTests
    {
        private PendingLevelUps _pending;

        [SetUp]
        public void SetUp()
        {
            _pending = new PendingLevelUps();
        }

        [Test]
        public void NothingToOpenWhenEmpty()
        {
            Assert.IsFalse(_pending.TryOpen());
            Assert.IsFalse(_pending.IsOpen);
        }

        [Test]
        public void OpensOnceUntilClosed()
        {
            _pending.Add();
            _pending.Add();
            Assert.IsTrue(_pending.TryOpen());
            Assert.IsTrue(_pending.IsOpen);
            Assert.IsFalse(_pending.TryOpen());
        }

        [Test]
        public void QueuedLevelsOpenOneAfterAnother()
        {
            _pending.Add();
            _pending.Add();
            _pending.Add();
            var opened = 0;
            while (_pending.TryOpen())
            {
                opened++;
                _pending.Close();
            }

            Assert.AreEqual(3, opened);
            Assert.IsFalse(_pending.IsOpen);
        }

        [Test]
        public void LevelAddedWhileOpenWaitsForClose()
        {
            _pending.Add();
            _pending.TryOpen();
            _pending.Add();
            Assert.IsFalse(_pending.TryOpen());
            _pending.Close();
            Assert.IsTrue(_pending.TryOpen());
        }
    }
}

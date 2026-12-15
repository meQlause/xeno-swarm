using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class TeamLevelQueueTests
    {
        private static readonly ulong[] _pair = { 7UL, 9UL };

        [Test]
        public void OpenWithoutPendingLevelFails()
        {
            Assert.IsFalse(new TeamLevelQueue().TryOpen(_pair, out _));
        }

        [Test]
        public void OpenWithoutClientsKeepsTheLevelQueued()
        {
            var queue = new TeamLevelQueue();
            queue.AddLevel();
            Assert.IsFalse(queue.TryOpen(new ulong[0], out _));
            Assert.IsTrue(queue.TryOpen(_pair, out _));
        }

        [Test]
        public void SecondOpenWhileOpenFails()
        {
            var queue = new TeamLevelQueue();
            queue.AddLevel();
            queue.AddLevel();
            Assert.IsTrue(queue.TryOpen(_pair, out _));
            Assert.IsFalse(queue.TryOpen(_pair, out _));
        }

        [Test]
        public void PickerAlternatesBetweenClients()
        {
            var queue = new TeamLevelQueue();
            var pickers = new ulong[4];
            for (var level = 0; level < pickers.Length; level++)
            {
                queue.AddLevel();
                queue.TryOpen(_pair, out pickers[level]);
                Assert.IsTrue(queue.TryPick(pickers[level], 0, 3));
            }

            CollectionAssert.AreEqual(new[] { 7UL, 9UL, 7UL, 9UL }, pickers);
        }

        [Test]
        public void PickByOtherClientIsRejected()
        {
            var queue = new TeamLevelQueue();
            queue.AddLevel();
            queue.TryOpen(_pair, out var picker);
            Assert.IsFalse(queue.TryPick(picker == 7UL ? 9UL : 7UL, 0, 3));
            Assert.IsTrue(queue.TryPick(picker, 0, 3));
        }

        [Test]
        public void PickOutOfRangeIsRejected()
        {
            var queue = new TeamLevelQueue();
            queue.AddLevel();
            queue.TryOpen(_pair, out var picker);
            Assert.IsFalse(queue.TryPick(picker, 3, 3));
            Assert.IsFalse(queue.TryPick(picker, -1, 3));
            Assert.IsTrue(queue.TryPick(picker, 2, 3));
        }

        [Test]
        public void PickWithoutOpenOfferIsRejected()
        {
            Assert.IsFalse(new TeamLevelQueue().TryPick(7UL, 0, 3));
        }

        [Test]
        public void LeavingPickerReopensTheLevelForTheRemainingClient()
        {
            var queue = new TeamLevelQueue();
            queue.AddLevel();
            queue.TryOpen(_pair, out var picker);
            Assert.IsTrue(queue.Release(picker));
            Assert.IsTrue(queue.TryOpen(new[] { picker == 7UL ? 9UL : 7UL }, out var next));
            Assert.AreNotEqual(picker, next);
        }

        [Test]
        public void LeavingBystanderChangesNothing()
        {
            var queue = new TeamLevelQueue();
            queue.AddLevel();
            queue.TryOpen(_pair, out var picker);
            Assert.IsFalse(queue.Release(picker == 7UL ? 9UL : 7UL));
            Assert.IsTrue(queue.TryPick(picker, 0, 3));
        }
    }
}

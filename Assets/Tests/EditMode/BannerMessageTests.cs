using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class BannerMessageTests
    {
        [TestCase("SUPPLY DROP: SHOTGUN", "SUPPLY DROP", "SHOTGUN")]
        [TestCase("Tujuan: Ikuti arah ke suar", "Tujuan", "Ikuti arah ke suar")]
        [TestCase("Ch2 Whispering Canyon", "CHAPTER 2", "WHISPERING CANYON")]
        [TestCase("WAVE 12", "", "WAVE 12")]
        [TestCase("Charge the beacon", "", "Charge the beacon")]
        [TestCase("", "", "")]
        public void TheKindOfMessageMovesAboveItsTitle(string text, string kicker, string title)
        {
            var message = BannerMessage.Parse(text);
            Assert.AreEqual(kicker, message.Kicker);
            Assert.AreEqual(title, message.Title);
        }

        [Test]
        public void LongerTextStaysLongerAndAWaitingMessageHurriesIt()
        {
            var brief = BannerMessage.Parse("WAVE 12");
            var wordy = BannerMessage.Parse("Defeat the guardian to open the way.");
            Assert.Greater(wordy.HoldSeconds(false), brief.HoldSeconds(false));
            Assert.Less(wordy.HoldSeconds(true), wordy.HoldSeconds(false));
        }

        [Test]
        public void MessagesShowInOrderAndARepeatIsShownOnce()
        {
            var queue = new BannerQueue();
            queue.Add(BannerMessage.Parse("WAVE 1"));
            queue.Add(BannerMessage.Parse("WAVE 1"));
            queue.Add(BannerMessage.Parse("SUPPLY DROP: LASER"));
            Assert.IsTrue(queue.TryNext(out var first));
            Assert.AreEqual("WAVE 1", first.Title);
            Assert.IsTrue(queue.HasWaiting);
            Assert.IsTrue(queue.TryNext(out var second));
            Assert.AreEqual("LASER", second.Title);
            Assert.IsFalse(queue.TryNext(out _));
        }

        [Test]
        public void AFullQueueDropsTheOldestWaitingMessage()
        {
            var queue = new BannerQueue();
            for (var wave = 1; wave <= 5; wave++)
            {
                queue.Add(BannerMessage.Parse("WAVE " + wave));
            }

            Assert.IsTrue(queue.TryNext(out var first));
            Assert.AreEqual("WAVE 3", first.Title);
        }
    }
}

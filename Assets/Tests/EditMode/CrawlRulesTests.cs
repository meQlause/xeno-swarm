using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class CrawlRulesTests
    {
        private static readonly CrawlTiming _timing = new CrawlTiming(4f, 1f, 1.5f);

        [Test]
        public void TravelEndsWhenTheCrawlEnds()
        {
            Assert.AreEqual(0f, CrawlRules.Travel(0f, _timing), 0.001f);
            Assert.AreEqual(0.5f, CrawlRules.Travel(2f, _timing), 0.001f);
            Assert.AreEqual(1f, CrawlRules.Travel(4.7f, _timing), 0.001f);
        }

        [Test]
        public void BodyStaysProneThenStandsUp()
        {
            Assert.AreEqual(1f, CrawlRules.Prone(3.9f, _timing), 0.001f);
            Assert.AreEqual(0.5f, CrawlRules.Prone(4.5f, _timing), 0.001f);
            Assert.AreEqual(0f, CrawlRules.Prone(5f, _timing), 0.001f);
        }

        [Test]
        public void FinishesAfterStandingUp()
        {
            Assert.IsFalse(CrawlRules.IsDone(4.9f, _timing));
            Assert.IsTrue(CrawlRules.IsDone(5f, _timing));
        }
    }
}

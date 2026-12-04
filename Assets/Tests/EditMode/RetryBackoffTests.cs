using ALS.Streaming;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class RetryBackoffTests
    {
        [Test]
        public void ReadyAtStart()
        {
            Assert.IsTrue(new RetryBackoff(2f, 3).IsReady(0f));
        }

        [Test]
        public void WaitsTheDelayAfterAFailure()
        {
            var backoff = new RetryBackoff(2f, 3);
            backoff.Fail(10f);
            Assert.IsFalse(backoff.IsReady(11.9f));
            Assert.IsTrue(backoff.IsReady(12f));
        }

        [Test]
        public void GivesUpAfterMaxTries()
        {
            var backoff = new RetryBackoff(1f, 2);
            backoff.Fail(0f);
            Assert.IsFalse(backoff.IsGivenUp);
            backoff.Fail(1f);
            Assert.IsTrue(backoff.IsGivenUp);
            Assert.IsFalse(backoff.IsReady(100f));
        }

        [Test]
        public void SuccessResetsTheFailures()
        {
            var backoff = new RetryBackoff(1f, 2);
            backoff.Fail(0f);
            backoff.Succeed();
            backoff.Fail(5f);
            Assert.IsFalse(backoff.IsGivenUp);
        }
    }
}

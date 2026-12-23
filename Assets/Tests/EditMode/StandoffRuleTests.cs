using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StandoffRuleTests
    {
        private const float Step = 0.1f;
        private readonly StandoffRule _rule = new StandoffRule(new StandoffTuning());

        [SetUp]
        public void Restart() => _rule.Reset();

        [Test]
        public void HoldsGroundWhileThePlayerIsFar()
        {
            Assert.IsFalse(_rule.Tick(Step, 12f));
        }

        [Test]
        public void BacksOffWhenApproachedAndStopsAtSafeDistance()
        {
            Assert.IsTrue(_rule.Tick(Step, 4f));
            Assert.IsTrue(_rule.Tick(Step, 7f));
            Assert.IsFalse(_rule.Tick(Step, 8f));
        }

        [Test]
        public void CorneredSpitterStandsAndFiresBeforeRetreatingAgain()
        {
            Assert.IsTrue(_rule.Tick(Step, 2f));
            Assert.IsFalse(_rule.Tick(1.7f, 2f));
            Assert.IsFalse(_rule.Tick(1.5f, 2f));
            Assert.IsTrue(_rule.Tick(0.6f, 2f));
        }
    }
}

using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class BurrowCycleTests
    {
        private BurrowCycle _cycle;
        private int _tells;

        [SetUp]
        public void Create()
        {
            _tells = 0;
            _cycle = new BurrowCycle(new BurrowTuning());
            _cycle.Told += () => _tells++;
        }

        [Test]
        public void TunnelsUntilItIsUnderThePlayer()
        {
            _cycle.Tick(2f, 10f);
            Assert.AreEqual(BurrowPhase.Tunnel, _cycle.Phase);
            Assert.IsTrue(_cycle.IsBuried);
            _cycle.Tick(0.1f, 1f);
            Assert.AreEqual(BurrowPhase.Tell, _cycle.Phase);
            Assert.AreEqual(1, _tells);
        }

        [Test]
        public void EruptionHitsOnlyAPlayerWhoStayedOnTheSpot()
        {
            ReachTell();
            Assert.IsFalse(_cycle.Tick(1f, 1f));
            Assert.IsTrue(_cycle.Tick(0.6f, 1f));
            Assert.IsFalse(_cycle.IsBuried);
            _cycle.Reset();
            ReachTell();
            Assert.IsFalse(_cycle.Tick(1.6f, 5f));
            Assert.AreEqual(BurrowPhase.Surfaced, _cycle.Phase);
        }

        [Test]
        public void DivesBackAfterFourSeconds()
        {
            ReachTell();
            _cycle.Tick(1.6f, 5f);
            _cycle.Tick(3.9f, 5f);
            Assert.AreEqual(BurrowPhase.Surfaced, _cycle.Phase);
            _cycle.Tick(0.2f, 5f);
            Assert.AreEqual(BurrowPhase.Dive, _cycle.Phase);
            _cycle.Tick(0.7f, 5f);
            Assert.AreEqual(BurrowPhase.Tunnel, _cycle.Phase);
        }

        [Test]
        public void SurfacesOnItsOwnWhenThePlayerIsOutOfReach()
        {
            _cycle.Tick(8.1f, 40f);
            Assert.AreEqual(BurrowPhase.Tell, _cycle.Phase);
        }

        private void ReachTell()
        {
            _cycle.Tick(1.3f, 1f);
            Assert.AreEqual(BurrowPhase.Tell, _cycle.Phase);
        }
    }
}

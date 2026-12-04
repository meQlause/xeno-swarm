using ALS.Core;
using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CrawlerStatusTests
    {
        private CrawlerStatus _status;

        [SetUp]
        public void CreateStatus()
        {
            _status = new CrawlerStatus();
        }

        [Test]
        public void StartsAtFullSpeedWithoutLure()
        {
            Assert.AreEqual(1f, _status.SpeedScale);
            Assert.IsFalse(_status.IsStunned);
            Assert.IsFalse(_status.HasLure);
        }

        [Test]
        public void SlowLastsItsSeconds()
        {
            _status.Apply(new StaggerImpulse(Vector3.forward, 0.5f, 1f));
            Assert.AreEqual(0.5f, _status.SpeedScale);
            Assert.IsFalse(_status.IsStunned);
            _status.Tick(1.1f);
            Assert.AreEqual(1f, _status.SpeedScale);
        }

        [Test]
        public void ZeroScaleIsAStun()
        {
            _status.Apply(new StaggerImpulse(Vector3.forward, 0f, 1f));
            Assert.IsTrue(_status.IsStunned);
            _status.Tick(1.1f);
            Assert.IsFalse(_status.IsStunned);
        }

        [Test]
        public void StrongerSlowWinsWhileActive()
        {
            _status.Apply(new StaggerImpulse(Vector3.forward, 0f, 1f));
            _status.Apply(new StaggerImpulse(Vector3.forward, 0.5f, 2f));
            Assert.IsTrue(_status.IsStunned);
            _status.Tick(1.5f);
            Assert.AreEqual(0f, _status.SpeedScale);
        }

        [Test]
        public void LureHoldsItsPointUntilItExpires()
        {
            _status.Lure(new Vector3(4f, 0f, 1f), 1f);
            Assert.IsTrue(_status.HasLure);
            Assert.AreEqual(new Vector3(4f, 0f, 1f), _status.LurePoint);
            _status.Tick(1.1f);
            Assert.IsFalse(_status.HasLure);
        }

        [Test]
        public void ResetClearsEverything()
        {
            _status.Apply(new StaggerImpulse(Vector3.forward, 0f, 5f));
            _status.Lure(Vector3.one, 5f);
            _status.Reset();
            Assert.AreEqual(1f, _status.SpeedScale);
            Assert.IsFalse(_status.HasLure);
        }
    }
}

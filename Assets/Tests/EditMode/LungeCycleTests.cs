using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class LungeCycleTests
    {
        private const float Step = 0.05f;
        private readonly LungeCycle _cycle = new LungeCycle(new LungeTuning());

        [SetUp]
        public void Restart() => _cycle.Reset();

        [Test]
        public void ProwlsUntilThePlayerIsInRange()
        {
            _cycle.Tick(5f, Vector3.forward * 20f);
            Assert.AreEqual(LungePhase.Prowl, _cycle.Phase);
            _cycle.Tick(Step, Vector3.forward * 7f);
            Assert.AreEqual(LungePhase.WindUp, _cycle.Phase);
        }

        [Test]
        public void DashKeepsTheDirectionChosenAtLaunch()
        {
            Launch(Vector3.forward * 7f);
            var velocity = _cycle.Velocity;
            _cycle.Tick(Step, Vector3.right * 7f);
            Assert.AreEqual(velocity, _cycle.Velocity);
            Assert.AreEqual(14f, velocity.magnitude, 0.001f);
        }

        [Test]
        public void DashHitsOnceThenRecovers()
        {
            Launch(Vector3.forward * 7f);
            Assert.IsTrue(_cycle.Tick(Step, Vector3.forward));
            Assert.IsFalse(_cycle.Tick(Step, Vector3.forward));
            _cycle.Tick(0.6f, Vector3.forward);
            Assert.AreEqual(LungePhase.Recover, _cycle.Phase);
            _cycle.Tick(1f, Vector3.forward);
            Assert.AreEqual(LungePhase.Prowl, _cycle.Phase);
        }

        [Test]
        public void ARolledAwayPlayerIsMissed()
        {
            Launch(Vector3.forward * 7f);
            var time = 0f;
            while (_cycle.Phase == LungePhase.Dash)
            {
                Assert.IsFalse(_cycle.Tick(Step, Vector3.right * 4f));
                Assert.Less(time, 1f);
                time += Step;
            }
        }

        private void Launch(Vector3 toTarget)
        {
            _cycle.Tick(3f, toTarget);
            _cycle.Tick(0.6f, toTarget);
            Assert.AreEqual(LungePhase.Dash, _cycle.Phase);
        }
    }
}

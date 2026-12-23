using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class GlideGateTests
    {
        private const float Step = 1f / 60f;
        private const float RunSpeed = 6f;
        private GlideData _data;
        private GlideGate _gate;

        [SetUp]
        public void CreateGate()
        {
            _data = ScriptableObject.CreateInstance<GlideData>();
            _gate = new GlideGate(_data);
        }

        [TearDown]
        public void DestroyData()
        {
            Object.DestroyImmediate(_data);
        }

        [TestCase(0f, false)]
        [TestCase(45f, false)]
        [TestCase(90f, true)]
        [TestCase(-90f, true)]
        [TestCase(180f, true)]
        public void GlidesOnlyWhenTravelLeavesTheFacing(float angle, bool isGliding)
        {
            _gate.Step(Heading(angle) * RunSpeed, Step);
            Assert.AreEqual(isGliding, _gate.IsGliding);
        }

        [Test]
        public void StepsBackSlowlyOnFoot()
        {
            _gate.Step(Vector3.back * (_data.EnterSpeed - 0.1f), Step);
            Assert.IsFalse(_gate.IsGliding);
        }

        [Test]
        public void KeepsGlidingBetweenTheExitAndEnterAngle()
        {
            var between = Heading((_data.EnterAngle + _data.ExitAngle) * 0.5f) * RunSpeed;
            _gate.Step(between, Step);
            Assert.IsFalse(_gate.IsGliding);
            _gate.Step(Vector3.back * RunSpeed, Step);
            _gate.Step(between, Step);
            Assert.IsTrue(_gate.IsGliding);
        }

        [Test]
        public void SurvivesTheShortStopOfAReversal()
        {
            _gate.Step(Vector3.left * RunSpeed, Step);
            _gate.Step(Vector3.zero, _data.SlowHoldSeconds * 0.5f);
            Assert.IsTrue(_gate.IsGliding);
            _gate.Step(Vector3.right * RunSpeed, Step);
            Assert.IsTrue(_gate.IsGliding);
        }

        [Test]
        public void LandsAfterStandingStill()
        {
            _gate.Step(Vector3.back * RunSpeed, Step);
            _gate.Step(Vector3.zero, _data.SlowHoldSeconds + Step);
            Assert.IsFalse(_gate.IsGliding);
        }

        [Test]
        public void GroundEndsTheGlideAtOnce()
        {
            _gate.Step(Vector3.back * RunSpeed, Step);
            _gate.Ground();
            Assert.IsFalse(_gate.IsGliding);
        }

        private static Vector3 Heading(float angle)
        {
            return Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
        }
    }
}

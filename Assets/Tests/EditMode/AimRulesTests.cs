using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class AimRulesTests
    {
        private const float Delta = 0.001f;
        private AimRules _rules;

        [SetUp]
        public void SetUp()
        {
            _rules = new AimRules(0.35f, 900f, 0.1f);
        }

        [Test]
        public void StickPastThresholdIsAiming()
        {
            Assert.IsTrue(_rules.IsAiming(new Vector2(0.4f, 0f)));
            Assert.IsFalse(_rules.IsAiming(new Vector2(0.3f, 0f)));
        }

        [Test]
        public void TurnsTowardAimAtLimitedRate()
        {
            Assert.AreEqual(90f, _rules.Step(0f, Vector3.right, Vector3.zero, 0.1f), Delta);
            Assert.AreEqual(90f, _rules.Step(0f, Vector3.right, Vector3.zero, 1f), Delta);
        }

        [Test]
        public void WithoutAimFacesMoveDirection()
        {
            Assert.AreEqual(180f, _rules.Step(0f, Vector3.zero, Vector3.back * 3f, 1f), Delta);
        }

        [Test]
        public void IdleKeepsCurrentYaw()
        {
            Assert.AreEqual(33f, _rules.Step(33f, Vector3.zero, Vector3.right * 0.05f, 1f), Delta);
        }

        [Test]
        public void AimWinsOverMoveDirection()
        {
            Assert.AreEqual(90f, _rules.Step(90f, Vector3.right, Vector3.back * 3f, 1f), Delta);
        }

        [Test]
        public void TurnsTheShortWayAround()
        {
            Assert.AreEqual(354.5f, _rules.Step(350f, Vector3.forward, Vector3.zero, 0.005f), Delta);
            Assert.AreEqual(0f, _rules.Step(350f, Vector3.forward, Vector3.zero, 1f), Delta);
        }
    }
}

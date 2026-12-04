using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class MoveRulesTests
    {
        private const float Delta = 0.001f;
        private MoveRules _rules;

        [SetUp]
        public void SetUp()
        {
            _rules = new MoveRules(6f, 40f, 50f, 0.15f);
        }

        [Test]
        public void StickUpMovesAlongCameraForward()
        {
            var world = MoveRules.ToWorld(Vector2.up, 45f);
            Assert.AreEqual(Mathf.Sin(Mathf.PI / 4f), world.x, Delta);
            Assert.AreEqual(Mathf.Cos(Mathf.PI / 4f), world.z, Delta);
        }

        [Test]
        public void InsideDeadZoneDoesNotMove()
        {
            var velocity = _rules.Step(Vector3.zero, new Vector3(0.1f, 0f, 0f), 1f, 1f);
            Assert.AreEqual(Vector3.zero, velocity);
        }

        [Test]
        public void SpeedScaleRaisesTopSpeed()
        {
            var velocity = _rules.Step(Vector3.zero, Vector3.right, 10f, 1.08f);
            Assert.AreEqual(6.48f, velocity.magnitude, Delta);
        }

        [Test]
        public void FullStickReachesMaxSpeedAndNoMore()
        {
            var velocity = _rules.Step(Vector3.zero, Vector3.right, 10f, 1f);
            Assert.AreEqual(6f, velocity.magnitude, Delta);
        }

        [Test]
        public void AccelerationIsLimited()
        {
            var velocity = _rules.Step(Vector3.zero, Vector3.right, 0.05f, 1f);
            Assert.AreEqual(2f, velocity.x, Delta);
        }

        [Test]
        public void ReleasedStickBrakesWithDeceleration()
        {
            var velocity = _rules.Step(new Vector3(6f, 0f, 0f), Vector3.zero, 0.1f, 1f);
            Assert.AreEqual(1f, velocity.x, Delta);
        }

        [Test]
        public void ClampKeepsPositionOnArenaEdge()
        {
            var clamped = MoveRules.ClampToArena(new Vector3(30f, 1f, 0f), new Vector2(0f, 0f), 16.5f);
            Assert.AreEqual(new Vector3(16.5f, 1f, 0f), clamped);
        }

        [Test]
        public void ClampLeavesInsidePositionAlone()
        {
            var inside = new Vector3(3f, 0f, 4f);
            Assert.AreEqual(inside, MoveRules.ClampToArena(inside, Vector2.zero, 16.5f));
        }

        [Test]
        public void FiringSlowsMovementByTheConfiguredScale()
        {
            Assert.AreEqual(0.85f, MoveRules.SpeedScale(0f, true, 0.85f), 0.0001f);
            Assert.AreEqual(1.2f, MoveRules.SpeedScale(0.2f, false, 0.85f), 0.0001f);
        }
    }
}

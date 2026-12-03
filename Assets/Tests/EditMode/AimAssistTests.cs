using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class AimAssistTests
    {
        private AimAssist _assist;

        [SetUp]
        public void SetUp()
        {
            _assist = new AimAssist(12f, 14f);
        }

        [Test]
        public void SnapsToTargetInsideCone()
        {
            var targets = new[] { new Vector3(1f, 0f, 10f) };
            var result = _assist.Resolve(Vector3.zero, Vector3.forward, targets, 1);
            Assert.AreEqual(targets[0].normalized.x, result.x, 0.001f);
        }

        [Test]
        public void KeepsRawAimWhenOutsideCone()
        {
            var targets = new[] { new Vector3(5f, 0f, 5f) };
            Assert.AreEqual(Vector3.forward, _assist.Resolve(Vector3.zero, Vector3.forward, targets, 1));
        }

        [Test]
        public void KeepsRawAimWhenTooFar()
        {
            var targets = new[] { new Vector3(0f, 0f, 15f) };
            Assert.AreEqual(Vector3.forward, _assist.Resolve(Vector3.zero, Vector3.forward, targets, 1));
        }

        [Test]
        public void PicksNearestCandidate()
        {
            var targets = new[] { new Vector3(0f, 0f, 12f), new Vector3(1f, 0f, 6f), new Vector3(0f, 0f, 9f) };
            var result = _assist.Resolve(Vector3.zero, Vector3.forward, targets, 3);
            Assert.AreEqual(new Vector3(1f, 0f, 6f).normalized.x, result.x, 0.001f);
        }

        [Test]
        public void IgnoresBufferEntriesBeyondCount()
        {
            var targets = new[] { new Vector3(0f, 0f, 5f) };
            Assert.AreEqual(Vector3.forward, _assist.Resolve(Vector3.zero, Vector3.forward, targets, 0));
        }
    }
}

using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class NearestRuleTests
    {
        [Test]
        public void EmptySourceHasNoTarget()
        {
            Assert.AreEqual(NearestRule.NoTarget, NearestRule.Index(Vector3.zero, new FixedTargets()));
        }

        [Test]
        public void SingleTargetIsAlwaysChosen()
        {
            var targets = new FixedTargets(new Vector3(50f, 0f, 20f));
            Assert.AreEqual(0, NearestRule.Index(Vector3.zero, targets));
        }

        [Test]
        public void NearerTargetWins()
        {
            var targets = new FixedTargets(new Vector3(10f, 0f, 0f), new Vector3(-3f, 0f, 1f));
            Assert.AreEqual(1, NearestRule.Index(Vector3.zero, targets));
            Assert.AreEqual(0, NearestRule.Index(new Vector3(9f, 0f, 0f), targets));
        }

        [Test]
        public void HeightDoesNotChangeTheChoice()
        {
            var targets = new FixedTargets(new Vector3(4f, 30f, 0f), new Vector3(5f, 0f, 0f));
            Assert.AreEqual(0, NearestRule.Index(Vector3.zero, targets));
        }

        [Test]
        public void TieKeepsTheFirstTarget()
        {
            var targets = new FixedTargets(new Vector3(2f, 0f, 0f), new Vector3(-2f, 0f, 0f));
            Assert.AreEqual(0, NearestRule.Index(Vector3.zero, targets));
        }

        private sealed class FixedTargets : ITargetSource
        {
            private readonly Vector3[] _positions;

            public FixedTargets(params Vector3[] positions)
            {
                _positions = positions;
            }

            public int Count => _positions.Length;

            public Vector3 PositionAt(int index) => _positions[index];
        }
    }
}

using ALS.Core;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class SpreadRulesTests
    {
        [Test]
        public void MiddleRollKeepsDirection()
        {
            var result = SpreadRules.Apply(Vector3.forward, 2f, new FixedRandom(0.5f));
            Assert.AreEqual(0f, Vector3.Angle(Vector3.forward, result), 0.001f);
        }

        [Test]
        public void ExtremeRollTurnsByMaxDegrees()
        {
            var result = SpreadRules.Apply(Vector3.forward, 2f, new FixedRandom(0f));
            Assert.AreEqual(2f, Vector3.Angle(Vector3.forward, result), 0.001f);
        }

        [Test]
        public void OppositeRollsTurnOppositeWays()
        {
            var left = SpreadRules.Apply(Vector3.forward, 2f, new FixedRandom(0f));
            var right = SpreadRules.Apply(Vector3.forward, 2f, new FixedRandom(1f));
            Assert.Less(left.x * right.x, 0f);
        }

        [Test]
        public void ZeroSpreadNeverTurns()
        {
            var result = SpreadRules.Apply(Vector3.right, 0f, new FixedRandom(0.9f));
            Assert.AreEqual(0f, Vector3.Angle(Vector3.right, result), 0.001f);
        }

        [Test]
        public void SingleBoltFanKeepsDirection()
        {
            var result = SpreadRules.Fan(Vector3.forward, 0, 1, 10f);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.forward, result), 0.001f);
        }

        [Test]
        public void TripleFanSpreadsByStepOnBothSides()
        {
            var left = SpreadRules.Fan(Vector3.forward, 0, 3, 10f);
            var middle = SpreadRules.Fan(Vector3.forward, 1, 3, 10f);
            var right = SpreadRules.Fan(Vector3.forward, 2, 3, 10f);
            Assert.AreEqual(10f, Vector3.Angle(Vector3.forward, left), 0.001f);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.forward, middle), 0.001f);
            Assert.AreEqual(20f, Vector3.Angle(left, right), 0.001f);
        }

        private sealed class FixedRandom : IRandomSource
        {
            private readonly float _value;

            public FixedRandom(float value)
            {
                _value = value;
            }

            public float NextValue()
            {
                return _value;
            }
        }
    }
}

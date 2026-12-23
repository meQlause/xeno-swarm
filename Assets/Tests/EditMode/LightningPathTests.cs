using ALS.Core;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class LightningPathTests
    {
        private const int PointCount = 9;
        private const float Sway = 0.1f;

        [Test]
        public void PathStartsAndEndsExactlyOnTheSpan()
        {
            var points = Draw(new Vector3(1f, 2f, 3f), new Vector3(1f, 2f, 13f), new FixedRandom(0.9f));
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(1f, 2f, 3f), points[0]), 0.0001f);
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(1f, 2f, 13f), points[PointCount - 1]), 0.0001f);
        }

        [Test]
        public void MiddlePointsLeaveTheStraightLineWithinTheSway()
        {
            var points = Draw(Vector3.zero, new Vector3(0f, 0f, 10f), new FixedRandom(0.9f));
            var middle = Mathf.Abs(points[PointCount / 2].x);
            Assert.Greater(middle, 0.1f);
            Assert.LessOrEqual(middle, 10f * Sway);
        }

        [Test]
        public void NeutralRandomKeepsTheLineStraight()
        {
            var points = Draw(Vector3.zero, new Vector3(0f, 0f, 8f), new FixedRandom(0.5f));
            Assert.AreEqual(0f, points[PointCount / 2].x, 0.0001f);
            Assert.AreEqual(4f, points[PointCount / 2].z, 0.0001f);
        }

        [Test]
        public void ZeroLengthSpanStaysOnThePoint()
        {
            var points = Draw(Vector3.one, Vector3.one, new FixedRandom(1f));
            Assert.AreEqual(0f, Vector3.Distance(Vector3.one, points[PointCount / 2]), 0.0001f);
        }

        private static Vector3[] Draw(Vector3 start, Vector3 end, IRandomSource random)
        {
            var points = new Vector3[PointCount];
            LightningPath.Fill(points, new LightningSpan(start, end, Sway), random);
            return points;
        }

        private sealed class FixedRandom : IRandomSource
        {
            private readonly float _value;

            public FixedRandom(float value) => _value = value;

            public float NextValue() => _value;
        }
    }
}

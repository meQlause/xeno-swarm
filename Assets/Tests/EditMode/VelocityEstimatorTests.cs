using ALS.Net;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class VelocityEstimatorTests
    {
        private const float Frame = 0.02f;

        [Test]
        public void FirstSampleReturnsZero()
        {
            var estimator = new VelocityEstimator(12f);

            Assert.AreEqual(Vector3.zero, estimator.Step(new Vector3(5f, 0f, 5f), Frame));
        }

        [Test]
        public void StandingStaysZero()
        {
            var estimator = new VelocityEstimator(12f);
            estimator.Step(Vector3.one, Frame);

            Assert.AreEqual(0f, estimator.Step(Vector3.one, Frame).magnitude, 0.0001f);
        }

        [Test]
        public void ConstantMotionConvergesToSpeed()
        {
            var estimator = new VelocityEstimator(12f);
            var velocity = Vector3.zero;
            for (var frame = 0; frame < 100; frame++)
            {
                velocity = estimator.Step(new Vector3(6f * Frame * frame, 0f, 0f), Frame);
            }

            Assert.AreEqual(6f, velocity.x, 0.05f);
        }

        [Test]
        public void VerticalMotionIsIgnored()
        {
            var estimator = new VelocityEstimator(12f);
            estimator.Step(Vector3.zero, Frame);

            Assert.AreEqual(0f, estimator.Step(new Vector3(0f, 3f, 0f), Frame).y, 0.0001f);
        }
    }
}

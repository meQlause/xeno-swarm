using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class SecondOrderDynamicsTests
    {
        private const float Step = 1f / 60f;

        [Test]
        public void ConvergesToTarget()
        {
            var spring = new SecondOrderDynamics(2f, 0.7f, 0f, Vector3.zero);
            var target = new Vector3(1f, 2f, 3f);
            for (var index = 0; index < 600; index++)
            {
                spring.Update(Step, target);
            }

            Assert.Less((spring.Value - target).magnitude, 0.01f);
        }

        [Test]
        public void UnderdampedOvershoots()
        {
            Assert.Greater(PeakTowardOne(0.3f, 0f), 1.05f);
        }

        [Test]
        public void DampedAtOrAboveOneDoesNotOvershoot()
        {
            Assert.LessOrEqual(PeakTowardOne(1f, 0f), 1.001f);
            Assert.LessOrEqual(PeakTowardOne(1.5f, 0f), 1.001f);
        }

        [Test]
        public void NegativeResponseAnticipates()
        {
            var spring = new SecondOrderDynamics(2f, 0.5f, -2f, Vector3.zero);
            var lowest = 0f;
            for (var index = 0; index < 120; index++)
            {
                lowest = Mathf.Min(lowest, spring.Update(Step, Vector3.right).x);
            }

            Assert.Less(lowest, -0.01f);
        }

        [Test]
        public void StaysFiniteAtLargeTimeStep()
        {
            var spring = new SecondOrderDynamics(10f, 0.3f, 0f, Vector3.zero);
            for (var index = 0; index < 200; index++)
            {
                spring.Update(0.5f, Vector3.right);
            }

            Assert.IsFalse(float.IsNaN(spring.Value.x));
            Assert.AreEqual(1f, spring.Value.x, 0.1f);
        }

        [Test]
        public void KickPeaksAtRequestedDisplacement()
        {
            var spring = new SecondOrderDynamics(6f, 0.45f, 0f, Vector3.zero);
            spring.Kick(Vector3.right);
            var peak = 0f;
            for (var index = 0; index < 1000; index++)
            {
                peak = Mathf.Max(peak, spring.Update(0.001f, Vector3.zero).x);
            }

            Assert.AreEqual(1f, peak, 0.05f);
        }

        [Test]
        public void KickPeakDoesNotDependOnFrameRate()
        {
            var spring = new SecondOrderDynamics(6f, 0.45f, 0f, Vector3.zero);
            spring.Kick(Vector3.right);
            var peak = 0f;
            for (var index = 0; index < 60; index++)
            {
                peak = Mathf.Max(peak, spring.Update(Step * 2f, Vector3.zero).x);
            }

            Assert.AreEqual(1f, peak, 0.05f);
        }

        private static float PeakTowardOne(float damping, float response)
        {
            var spring = new SecondOrderDynamics(2f, damping, response, Vector3.zero);
            var peak = 0f;
            for (var index = 0; index < 600; index++)
            {
                peak = Mathf.Max(peak, spring.Update(Step, Vector3.right).x);
            }

            return peak;
        }
    }
}

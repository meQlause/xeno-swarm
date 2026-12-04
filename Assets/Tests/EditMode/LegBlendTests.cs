using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class LegBlendTests
    {
        private const float Delta = 0.001f;

        [Test]
        public void ForwardWhenMovingWhereBodyFaces()
        {
            var blend = LegBlend.Compute(Vector3.right * 6f, 90f, 6f, 0.1f);
            Assert.AreEqual(0f, blend.x, Delta);
            Assert.AreEqual(1f, blend.y, Delta);
        }

        [Test]
        public void BackwardWhenMovingOppositeToFacing()
        {
            var blend = LegBlend.Compute(Vector3.back * 3f, 0f, 6f, 0.1f);
            Assert.AreEqual(-0.5f, blend.y, Delta);
        }

        [Test]
        public void StrafeRightWhenMovingToBodyRight()
        {
            var blend = LegBlend.Compute(Vector3.right * 6f, 0f, 6f, 0.1f);
            Assert.AreEqual(1f, blend.x, Delta);
            Assert.AreEqual(0f, blend.y, Delta);
        }

        [Test]
        public void IdleUnderIdleSpeed()
        {
            Assert.AreEqual(Vector2.zero, LegBlend.Compute(Vector3.right * 0.05f, 0f, 6f, 0.1f));
        }

        [Test]
        public void PlaybackSpeedMatchesGroundSpeedOverClipSpeed()
        {
            Assert.AreEqual(0.5f, LegBlend.PlaybackSpeed(3f, 6f, 0.1f), Delta);
            Assert.AreEqual(1f, LegBlend.PlaybackSpeed(0.05f, 6f, 0.1f), Delta);
        }
    }
}

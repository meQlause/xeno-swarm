using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ShotRulesTests
    {
        [Test]
        public void OriginNearAvatarIsPlausible()
        {
            Assert.IsTrue(ShotRules.IsOriginPlausible(new Vector3(1f, 5f, 0f), Vector3.zero, 3f));
        }

        [Test]
        public void OriginFarFromAvatarIsRejected()
        {
            Assert.IsFalse(ShotRules.IsOriginPlausible(new Vector3(0f, 0f, 4f), Vector3.zero, 3f));
        }

        [Test]
        public void YawZeroPointsAlongForward()
        {
            Assert.AreEqual(0f, Vector3.Distance(Vector3.forward, ShotRules.DirectionFromYaw(0f)), 0.0001f);
        }

        [Test]
        public void YawNinetyPointsRight()
        {
            Assert.AreEqual(0f, Vector3.Distance(Vector3.right, ShotRules.DirectionFromYaw(90f)), 0.0001f);
        }

        [Test]
        public void YawOfRoundTripsDirection()
        {
            var direction = new Vector3(-0.6f, 0f, 0.8f);
            var rebuilt = ShotRules.DirectionFromYaw(ShotRules.YawOf(direction));
            Assert.AreEqual(0f, Vector3.Distance(direction, rebuilt), 0.0001f);
        }
    }
}

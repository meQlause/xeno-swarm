using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ObstacleAvoidanceTests
    {
        private static readonly Vector3 _wallNormal = new Vector3(-1f, 0f, 0f);
        private static readonly Vector3 _slideUp = new Vector3(0f, 0f, 1f);

        [Test]
        public void FarObstacleLeavesVelocityUntouched()
        {
            var velocity = new Vector3(3f, 0f, 0f);
            var result = ObstacleAvoidance.Deflect(velocity, _wallNormal, _slideUp, 0f);
            Assert.AreEqual(3f, result.x, 0.0001f);
            Assert.AreEqual(0f, result.z, 0.0001f);
        }

        [Test]
        public void ContactRemovesInwardSpeed()
        {
            var result = ObstacleAvoidance.Deflect(new Vector3(3f, 0f, 0f), _wallNormal, _slideUp, 1f);
            Assert.AreEqual(0f, result.x, 0.0001f);
        }

        [Test]
        public void HeadOnContactSlidesAtFullSpeedAlongTheChosenSide()
        {
            var result = ObstacleAvoidance.Deflect(new Vector3(3f, 0f, 0f), _wallNormal, _slideUp, 1f);
            Assert.AreEqual(3f, result.z, 0.0001f);
        }

        [Test]
        public void OppositeSideSlidesTheOtherWay()
        {
            var result = ObstacleAvoidance.Deflect(new Vector3(3f, 0f, 0f), _wallNormal, -_slideUp, 1f);
            Assert.AreEqual(-3f, result.z, 0.0001f);
        }

        [Test]
        public void MovingAwayFromObstacleIsUntouched()
        {
            var velocity = new Vector3(-3f, 0f, 1f);
            var result = ObstacleAvoidance.Deflect(velocity, _wallNormal, _slideUp, 1f);
            Assert.AreEqual(velocity.x, result.x, 0.0001f);
            Assert.AreEqual(velocity.z, result.z, 0.0001f);
        }

        [Test]
        public void DeflectionKeepsSpeed()
        {
            var velocity = new Vector3(2f, 0f, 1f);
            var result = ObstacleAvoidance.Deflect(velocity, _wallNormal, _slideUp, 0.5f);
            Assert.AreEqual(velocity.magnitude, result.magnitude, 0.0001f);
        }
    }
}

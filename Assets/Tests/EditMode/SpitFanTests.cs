using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class SpitFanTests
    {
        private const float Tolerance = 0.01f;

        [Test]
        public void MiddleDirectionIsForward()
        {
            var buffer = new Vector3[3];
            SpitFan.Fill(buffer, Vector3.forward, 20f);
            Assert.AreEqual(0f, Vector3.Angle(buffer[1], Vector3.forward), Tolerance);
        }

        [Test]
        public void OuterDirectionsSpanTotalAngle()
        {
            var buffer = new Vector3[3];
            SpitFan.Fill(buffer, Vector3.forward, 20f);
            Assert.AreEqual(20f, Vector3.Angle(buffer[0], buffer[2]), Tolerance);
            Assert.AreEqual(10f, Vector3.Angle(buffer[0], Vector3.forward), Tolerance);
        }

        [Test]
        public void FanIsSymmetricAroundRotatedForward()
        {
            var buffer = new Vector3[3];
            SpitFan.Fill(buffer, Vector3.right, 20f);
            Assert.AreEqual(10f, Vector3.Angle(buffer[0], Vector3.right), Tolerance);
            Assert.AreEqual(10f, Vector3.Angle(buffer[2], Vector3.right), Tolerance);
            Assert.AreEqual(0f, Vector3.Angle(buffer[1], Vector3.right), Tolerance);
        }

        [Test]
        public void SingleDirectionPointsForward()
        {
            var buffer = new Vector3[1];
            SpitFan.Fill(buffer, Vector3.forward, 20f);
            Assert.AreEqual(0f, Vector3.Angle(buffer[0], Vector3.forward), Tolerance);
        }
    }
}

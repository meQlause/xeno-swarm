using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class SpawnRingTests
    {
        private const float Tolerance = 0.01f;

        [Test]
        public void PositionsLieOnRadiusAroundCenter()
        {
            var center = new Vector3(3f, 0f, -2f);
            var buffer = new Vector3[8];
            SpawnRing.Fill(buffer, center, 4f);
            foreach (var position in buffer)
            {
                Assert.AreEqual(4f, Vector3.Distance(center, position), Tolerance);
            }
        }

        [Test]
        public void PositionsAreEvenlySpaced()
        {
            var buffer = new Vector3[8];
            SpawnRing.Fill(buffer, Vector3.zero, 4f);
            Assert.AreEqual(45f, Vector3.Angle(buffer[0], buffer[1]), Tolerance);
            Assert.AreEqual(45f, Vector3.Angle(buffer[7], buffer[0]), Tolerance);
        }
    }
}

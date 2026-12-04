using ALS.Atmosphere;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class AtmosphereMathTests
    {
        [Test]
        public void SunRotationPitchesDownByElevation()
        {
            var direction = AtmosphereMath.SunRotation(30f, 0f) * Vector3.forward;
            Assert.AreEqual(-Mathf.Sin(30f * Mathf.Deg2Rad), direction.y, 0.0001f);
        }

        [Test]
        public void SunRotationTurnsToAzimuth()
        {
            var direction = AtmosphereMath.SunRotation(0f, 90f) * Vector3.forward;
            Assert.AreEqual(1f, direction.x, 0.0001f);
        }

        [Test]
        public void WindVectorPointsAlongHeading()
        {
            var wind = new WindSettings();
            var vector = AtmosphereMath.WindVector(wind);
            Assert.AreEqual(Mathf.Sin(wind.HeadingDegrees * Mathf.Deg2Rad) * wind.Strength, vector.x, 0.0001f);
            Assert.AreEqual(Mathf.Cos(wind.HeadingDegrees * Mathf.Deg2Rad) * wind.Strength, vector.y, 0.0001f);
        }

        [Test]
        public void WindVectorCarriesSpeedInW()
        {
            var wind = new WindSettings();
            Assert.AreEqual(wind.Speed, AtmosphereMath.WindVector(wind).w, 0.0001f);
        }

        [Test]
        public void FlickerFactorStaysWithinDepth()
        {
            for (var step = 0; step < 50; step++)
            {
                var factor = AtmosphereMath.FlickerFactor(step * 0.37f, 12.5f, 0.6f);
                Assert.That(factor, Is.InRange(0.4f, 1f));
            }
        }

        [Test]
        public void FlickerFactorIsSteadyWithoutDepth()
        {
            Assert.AreEqual(1f, AtmosphereMath.FlickerFactor(3.3f, 1.2f, 0f), 0.0001f);
        }
    }
}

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
    }
}

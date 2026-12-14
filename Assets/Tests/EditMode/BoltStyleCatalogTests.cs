using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BoltStyleCatalogTests
    {
        [Test]
        public void EachBoltWeaponHasDistinctColorAndShape()
        {
            var pistol = BoltStyleCatalog.For("pistol");
            var rifle = BoltStyleCatalog.For("rifle");
            var shotgun = BoltStyleCatalog.For("shotgun");
            var railgun = BoltStyleCatalog.For("railgun");
            var minigun = BoltStyleCatalog.For("minigun");
            var drone = BoltStyleCatalog.For("drone");

            Assert.AreNotEqual(pistol.CoreColor, rifle.CoreColor);
            Assert.AreNotEqual(rifle.CoreColor, shotgun.CoreColor);
            Assert.AreNotEqual(shotgun.CoreColor, railgun.CoreColor);
            Assert.AreNotEqual(railgun.CoreColor, minigun.CoreColor);
            Assert.AreNotEqual(minigun.CoreColor, drone.CoreColor);

            Assert.Greater(railgun.Scale.z, rifle.Scale.z);
            Assert.Greater(railgun.TrailWidth, pistol.TrailWidth);
            Assert.Greater(shotgun.Scale.x, minigun.Scale.x);
            Assert.Greater(drone.WobbleRadius, 0f);
        }

        [Test]
        public void BoltAnimationChangesScaleRotationAndHelixOffsetOverTime()
        {
            var drone = BoltStyleCatalog.For("drone");
            var startScale = BoltStyleCatalog.AnimatedScale(drone, 0f);
            var nextScale = BoltStyleCatalog.AnimatedScale(drone, 0.1f);
            Assert.AreNotEqual(startScale, nextScale);

            var startOffset = BoltStyleCatalog.AnimatedOffset(drone, 0f, 0.25f);
            var nextOffset = BoltStyleCatalog.AnimatedOffset(drone, 0.1f, 0.25f);
            Assert.AreNotEqual(startOffset, nextOffset);

            var startRot = BoltStyleCatalog.AnimatedRotation(drone, 0f);
            var nextRot = BoltStyleCatalog.AnimatedRotation(drone, 0.1f);
            Assert.Greater(Quaternion.Angle(startRot, nextRot), 10f);
        }
    }
}

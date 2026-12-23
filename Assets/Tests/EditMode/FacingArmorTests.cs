using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class FacingArmorTests
    {
        private readonly ArmorTuning _tuning = new ArmorTuning();
        private FacingArmor _armor;

        [SetUp]
        public void Create() => _armor = new FacingArmor(_tuning);

        [Test]
        public void ShotsIntoTheFrontBounce()
        {
            Assert.AreEqual(_tuning.FrontScale, _armor.Scale(Vector3.forward, Vector3.back));
        }

        [Test]
        public void ShotsIntoTheBackHitTheWeakSpot()
        {
            Assert.AreEqual(_tuning.BackScale, _armor.Scale(Vector3.forward, Vector3.forward));
        }

        [Test]
        public void FlanksTakeNormalDamage()
        {
            Assert.AreEqual(1f, _armor.Scale(Vector3.forward, Vector3.right));
        }

        [Test]
        public void DamageWithoutADirectionIgnoresTheArmor()
        {
            Assert.AreEqual(1f, _armor.Scale(Vector3.forward, Vector3.zero));
        }

        [Test]
        public void HeightDoesNotTurnTheArmor()
        {
            var steep = new Vector3(0f, -5f, -1f);
            Assert.AreEqual(_tuning.FrontScale, _armor.Scale(Vector3.forward, steep));
        }

        [Test]
        public void OnlyFacesTargetsInsideTheFrontArc()
        {
            Assert.IsTrue(_armor.IsFacing(Vector3.forward, Vector3.forward));
            Assert.IsFalse(_armor.IsFacing(Vector3.forward, Vector3.back));
        }
    }
}

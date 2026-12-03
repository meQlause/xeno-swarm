using ALS.Map;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class PropRulesTests
    {
        [Test]
        public void FullHealthIsNotDamaged()
        {
            Assert.IsFalse(PropRules.IsDamaged(60, 60, 0.5f));
        }

        [Test]
        public void JustAboveHalfIsNotDamaged()
        {
            Assert.IsFalse(PropRules.IsDamaged(31, 60, 0.5f));
        }

        [Test]
        public void ExactlyHalfIsDamaged()
        {
            Assert.IsTrue(PropRules.IsDamaged(30, 60, 0.5f));
        }

        [Test]
        public void ZeroHealthIsDamaged()
        {
            Assert.IsTrue(PropRules.IsDamaged(0, 60, 0.5f));
        }

        [Test]
        public void PointInsideRadiusIsWithin()
        {
            Assert.IsTrue(PropRules.IsWithin(Vector3.zero, new Vector3(3f, 0f, 2f), 4f));
        }

        [Test]
        public void PointOnRadiusIsWithin()
        {
            Assert.IsTrue(PropRules.IsWithin(Vector3.zero, new Vector3(4f, 0f, 0f), 4f));
        }

        [Test]
        public void PointOutsideRadiusIsNotWithin()
        {
            Assert.IsFalse(PropRules.IsWithin(Vector3.zero, new Vector3(3f, 0f, 3f), 4f));
        }

        [Test]
        public void HeightIsIgnoredForRadius()
        {
            Assert.IsTrue(PropRules.IsWithin(Vector3.zero, new Vector3(1f, 50f, 0f), 4f));
        }
    }
}

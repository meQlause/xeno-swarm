using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class OrbitRuleTests
    {
        [Test]
        public void CirclesSidewaysAtTheOrbitRadius()
        {
            var heading = OrbitRule.Heading(Vector3.forward * 6f, 6f, 1f);
            Assert.AreEqual(1f, heading.x, 0.001f);
            Assert.AreEqual(0f, heading.z, 0.001f);
        }

        [Test]
        public void SideMirrorsTheCircle()
        {
            Assert.Less(OrbitRule.Heading(Vector3.forward * 6f, 6f, -1f).x, 0f);
        }

        [TestCase(9f, 1f)]
        [TestCase(3f, -1f)]
        public void CorrectsTowardTheRadius(float distance, float expectedSign)
        {
            var heading = OrbitRule.Heading(Vector3.forward * distance, 6f, 1f);
            Assert.Greater(heading.z * expectedSign, 0f);
        }
    }
}

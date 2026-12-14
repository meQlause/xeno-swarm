using ALS.Editor.Art;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ContactShadowShapeTests
    {
        [Test]
        public void AlphaIsDarkestAtCentreAndClearAtRim()
        {
            Assert.AreEqual(1f, ContactShadowShape.AlphaAt(0f), 0.0001f);
            Assert.AreEqual(0f, ContactShadowShape.AlphaAt(1f), 0.0001f);
            Assert.AreEqual(0f, ContactShadowShape.AlphaAt(1.5f), 0.0001f);
        }

        [Test]
        public void AlphaFallsOffMonotonically()
        {
            Assert.Greater(ContactShadowShape.AlphaAt(0.3f), ContactShadowShape.AlphaAt(0.6f));
            Assert.Greater(ContactShadowShape.AlphaAt(0.6f), ContactShadowShape.AlphaAt(0.9f));
        }

        [Test]
        public void DiameterAveragesFootprintAndPads()
        {
            var diameter = ContactShadowShape.DiameterFor(new Vector3(2f, 5f, 4f), 1.2f);
            Assert.AreEqual(3.6f, diameter, 0.0001f);
        }
    }
}

using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ContactShadowRulesTests
    {
        [Test]
        public void GroundKindsKeepTheirContactShadow()
        {
            Assert.IsTrue(ContactShadowRules.ShowsContactShadow(StoryEnemyKind.Crawler));
            Assert.IsTrue(ContactShadowRules.ShowsContactShadow(StoryEnemyKind.Stalker));
            Assert.IsTrue(ContactShadowRules.ShowsContactShadow(StoryEnemyKind.Carapace));
        }

        [Test]
        public void AirborneSporelingHidesItsContactShadow()
        {
            Assert.IsFalse(ContactShadowRules.ShowsContactShadow(StoryEnemyKind.Sporeling));
        }
    }
}

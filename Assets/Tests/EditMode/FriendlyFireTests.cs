using ALS.Combat;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class FriendlyFireTests
    {
        [Test]
        public void PlayerDamageIsBlockedOnProtectedHolder()
        {
            Assert.IsTrue(FriendlyFire.Blocks(DamageTeam.Players, true));
        }

        [Test]
        public void PlayerDamageHitsUnprotectedHolder()
        {
            Assert.IsFalse(FriendlyFire.Blocks(DamageTeam.Players, false));
        }

        [Test]
        public void NeutralDamageAlwaysLands()
        {
            Assert.IsFalse(FriendlyFire.Blocks(DamageTeam.Neutral, true));
            Assert.IsFalse(FriendlyFire.Blocks(DamageTeam.Neutral, false));
        }
    }
}

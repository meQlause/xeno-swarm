using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ShotChargesTests
    {
        [Test]
        public void StartsEmpty()
        {
            Assert.IsFalse(new ShotCharges().HasCharges);
        }

        [Test]
        public void GrantedChargesRunOutAfterTheCount()
        {
            var charges = new ShotCharges();
            charges.Grant(3);
            charges.Consume();
            charges.Consume();
            Assert.IsTrue(charges.HasCharges);
            charges.Consume();
            Assert.IsFalse(charges.HasCharges);
            charges.Consume();
            Assert.IsFalse(charges.HasCharges);
        }
    }
}

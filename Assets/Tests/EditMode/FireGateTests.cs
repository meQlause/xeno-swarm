using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class FireGateTests
    {
        private const float Rate = 8f;

        [Test]
        public void FirstShotIsAccepted()
        {
            Assert.IsTrue(new FireGate(2f, 1.25f).TryAccept(0f, Rate));
        }

        [Test]
        public void BurstBeyondCreditIsRejected()
        {
            var gate = new FireGate(2f, 1.25f);
            Assert.IsTrue(gate.TryAccept(0f, Rate));
            Assert.IsTrue(gate.TryAccept(0f, Rate));
            Assert.IsFalse(gate.TryAccept(0f, Rate));
        }

        [Test]
        public void CreditRefillsAtRateWithTolerance()
        {
            var gate = new FireGate(1f, 1.25f);
            Assert.IsTrue(gate.TryAccept(0f, Rate));
            Assert.IsFalse(gate.TryAccept(0.05f, Rate));
            Assert.IsTrue(gate.TryAccept(0.15f, Rate));
        }

        [Test]
        public void HonestFullRateIsNeverDropped()
        {
            var gate = new FireGate(1f, 1.25f);
            for (var shot = 0; shot < 100; shot++)
            {
                Assert.IsTrue(gate.TryAccept(shot / Rate, Rate), "shot " + shot);
            }
        }

        [Test]
        public void FlooderIsCappedNearTolerance()
        {
            var gate = new FireGate(1f, 1.25f);
            var accepted = 0;
            for (var tick = 0; tick <= 1000; tick++)
            {
                accepted += gate.TryAccept(tick * 0.001f, Rate) ? 1 : 0;
            }

            Assert.LessOrEqual(accepted, 12);
            Assert.GreaterOrEqual(accepted, 8);
        }
    }
}

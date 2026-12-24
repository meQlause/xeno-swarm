using ALS.Player;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class DodgeChargeTests
    {
        private DodgeStateMachine _machine;

        [SetUp]
        public void CreateMachine()
        {
            _machine = new DodgeStateMachine(new DodgeTiming(0.04f, 0.45f, 0.12f, 2f));
        }

        [Test]
        public void ChargeCountsTheRealSecondsFromThePressToReady()
        {
            _machine.TryStart();
            Assert.AreEqual(2.61f, _machine.Charge.SecondsLeft, 0.001f);
            Assert.AreEqual(1f, _machine.Charge.Sweep, 0.001f);
            _machine.Tick(0.04f + 0.45f + 0.12f + 1f);
            Assert.AreEqual(1f, _machine.Charge.SecondsLeft, 0.001f);
            Assert.AreEqual(1f / 2.61f, _machine.Charge.Sweep, 0.001f);
            Assert.IsFalse(_machine.Charge.CanUse);
        }

        [Test]
        public void ChargeShortensWithTheRollUpgrade()
        {
            _machine.SetCooldownReduction(0.5f);
            _machine.TryStart();
            Assert.AreEqual(2.11f, _machine.Charge.SecondsLeft, 0.001f);
        }

        [Test]
        public void ChargeStaysUsableWhileASecondRollIsLeft()
        {
            _machine.SetCharges(2);
            Assert.AreEqual(2, _machine.Charge.UsesLeft);
            _machine.TryStart();
            Assert.IsFalse(_machine.Charge.CanUse);
            _machine.Tick(0.7f);
            Assert.AreEqual(1, _machine.Charge.UsesLeft);
            Assert.IsTrue(_machine.Charge.CanUse);
            Assert.IsFalse(_machine.Charge.IsReady);
        }
    }
}

using ALS.Player;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class DodgeStateMachineTests
    {
        private DodgeStateMachine _machine;

        [SetUp]
        public void CreateMachine()
        {
            _machine = new DodgeStateMachine(new DodgeTiming(0.04f, 0.45f, 0.12f, 2f));
        }

        [Test]
        public void StartsReady()
        {
            Assert.AreEqual(DodgePhase.Ready, _machine.Phase);
            Assert.AreEqual(0f, _machine.CooldownFill);
        }

        [Test]
        public void WalksThroughEveryPhaseInOrder()
        {
            Assert.IsTrue(_machine.TryStart());
            Assert.AreEqual(DodgePhase.Anticipation, _machine.Phase);
            _machine.Tick(0.05f);
            Assert.AreEqual(DodgePhase.Airborne, _machine.Phase);
            _machine.Tick(0.45f);
            Assert.AreEqual(DodgePhase.Landing, _machine.Phase);
            _machine.Tick(0.12f);
            Assert.AreEqual(DodgePhase.Cooldown, _machine.Phase);
            _machine.Tick(2f);
            Assert.AreEqual(DodgePhase.Ready, _machine.Phase);
        }

        [Test]
        public void CannotStartUntilCooldownEnds()
        {
            _machine.TryStart();
            _machine.Tick(0.7f);
            Assert.AreEqual(DodgePhase.Cooldown, _machine.Phase);
            Assert.IsFalse(_machine.TryStart());
            _machine.Tick(1.9f);
            Assert.IsFalse(_machine.TryStart());
            _machine.Tick(0.2f);
            Assert.IsTrue(_machine.TryStart());
        }

        [Test]
        public void ProgressRunsFromZeroToOneWhileAirborne()
        {
            _machine.TryStart();
            _machine.Tick(0.04f + 0.225f);
            Assert.AreEqual(DodgePhase.Airborne, _machine.Phase);
            Assert.AreEqual(0.5f, _machine.Progress, 0.01f);
        }

        [Test]
        public void CooldownFillDrainsAfterLanding()
        {
            _machine.TryStart();
            _machine.Tick(0.04f + 0.45f + 0.12f + 1f);
            Assert.AreEqual(0.5f, _machine.CooldownFill, 0.01f);
        }

        [Test]
        public void BusyFromStartUntilCooldown()
        {
            Assert.IsFalse(_machine.IsBusy);
            _machine.TryStart();
            Assert.IsTrue(_machine.IsBusy);
            _machine.Tick(0.2f);
            Assert.IsTrue(_machine.IsBusy);
            _machine.Tick(0.5f);
            Assert.AreEqual(DodgePhase.Cooldown, _machine.Phase);
            Assert.IsFalse(_machine.IsBusy);
        }

        [Test]
        public void ZeroLengthAnticipationStartsAirborneAtOnce()
        {
            var jump = new DodgeStateMachine(new DodgeTiming(0f, 0.9f, 0.12f, 6f));
            jump.TryStart();
            jump.Tick(0.016f);
            Assert.AreEqual(DodgePhase.Airborne, jump.Phase);
        }

        [Test]
        public void ResetReturnsToReady()
        {
            _machine.TryStart();
            _machine.Reset();
            Assert.AreEqual(DodgePhase.Ready, _machine.Phase);
        }

        [Test]
        public void HugeTickSkipsThroughEveryPhase()
        {
            var phases = 0;
            _machine.PhaseChanged += _ => phases++;
            _machine.TryStart();
            _machine.Tick(10f);
            Assert.AreEqual(5, phases);
            Assert.AreEqual(DodgePhase.Ready, _machine.Phase);
        }

        [Test]
        public void CooldownReductionShortensTheCooldown()
        {
            _machine.SetCooldownReduction(0.9f);
            _machine.TryStart();
            _machine.Tick(0.04f + 0.45f + 0.12f + 1.15f);
            Assert.AreEqual(DodgePhase.Ready, _machine.Phase);
        }

        [Test]
        public void CooldownReductionNeverRemovesTheCooldownEntirely()
        {
            _machine.SetCooldownReduction(10f);
            _machine.TryStart();
            _machine.Tick(0.04f + 0.45f + 0.12f + 0.01f);
            Assert.AreEqual(DodgePhase.Cooldown, _machine.Phase);
        }

        [Test]
        public void SecondChargeLetsAnotherRollStartDuringTheCooldown()
        {
            _machine.SetCharges(2);
            _machine.TryStart();
            _machine.Tick(0.7f);
            Assert.AreEqual(DodgePhase.Cooldown, _machine.Phase);
            Assert.IsTrue(_machine.TryStart());
            Assert.AreEqual(DodgePhase.Anticipation, _machine.Phase);
        }

        [Test]
        public void SecondChargeDoesNotAllowAThirdRoll()
        {
            _machine.SetCharges(2);
            _machine.TryStart();
            _machine.Tick(0.7f);
            _machine.TryStart();
            _machine.Tick(0.7f);
            Assert.AreEqual(DodgePhase.Cooldown, _machine.Phase);
            Assert.IsFalse(_machine.TryStart());
        }

        [Test]
        public void ChargesRefillWhenTheCooldownEnds()
        {
            _machine.SetCharges(2);
            _machine.TryStart();
            _machine.Tick(0.7f);
            _machine.TryStart();
            _machine.Tick(10f);
            Assert.AreEqual(DodgePhase.Ready, _machine.Phase);
            _machine.TryStart();
            _machine.Tick(0.7f);
            Assert.IsTrue(_machine.TryStart());
        }

        [Test]
        public void OnlyTheSecondRollOfAChainIsChained()
        {
            _machine.SetCharges(2);
            _machine.TryStart();
            Assert.IsFalse(_machine.IsChained);
            _machine.Tick(0.7f);
            _machine.TryStart();
            Assert.IsTrue(_machine.IsChained);
            _machine.Tick(10f);
            _machine.TryStart();
            Assert.IsFalse(_machine.IsChained);
        }

        [Test]
        public void ASingleChargeCannotChain()
        {
            _machine.TryStart();
            _machine.Tick(0.7f);
            Assert.IsFalse(_machine.TryStart());
        }

        [Test]
        public void RollSecondsCountsFromTheStartOfTheRoll()
        {
            Assert.AreEqual(float.MaxValue, _machine.RollSeconds);
            _machine.TryStart();
            _machine.Tick(0.1f);
            Assert.AreEqual(0.1f, _machine.RollSeconds, 0.0001f);
            _machine.Tick(0.5f);
            Assert.AreEqual(float.MaxValue, _machine.RollSeconds);
        }
    }
}

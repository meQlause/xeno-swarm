using ALS.Audio;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class VoiceBudgetTests
    {
        private const int Shot = 0;
        private const int Boom = 1;

        [Test]
        public void DefaultGlobalCapIsTwentyFour()
        {
            Assert.AreEqual(24, VoiceBudget.DefaultGlobalCap);
        }

        [Test]
        public void FirstAcquireIsOk()
        {
            Assert.AreEqual(VoiceDecision.Allowed, Create(4).TryAcquire(Shot, 0f, 1f));
        }

        [Test]
        public void SecondAcquireInsideCooldownIsBlocked()
        {
            var budget = Create(4);
            budget.TryAcquire(Shot, 1f, 1f);
            Assert.AreEqual(VoiceDecision.BlockedByCooldown, budget.TryAcquire(Shot, 1.05f, 1f));
        }

        [Test]
        public void AcquireAfterCooldownIsOk()
        {
            var budget = Create(4);
            budget.TryAcquire(Shot, 1f, 1f);
            Assert.AreEqual(VoiceDecision.Allowed, budget.TryAcquire(Shot, 1.2f, 1f));
        }

        [Test]
        public void PerSoundCapBlocks()
        {
            var budget = Create(8);
            budget.TryAcquire(Shot, 0f, 5f);
            budget.TryAcquire(Shot, 1f, 5f);
            Assert.AreEqual(VoiceDecision.BlockedByCap, budget.TryAcquire(Shot, 2f, 5f));
        }

        [Test]
        public void GlobalCapBlocksOtherSounds()
        {
            var budget = Create(2);
            budget.TryAcquire(Boom, 0f, 5f);
            budget.TryAcquire(Boom, 0f, 5f);
            Assert.AreEqual(VoiceDecision.BlockedByCap, budget.TryAcquire(Shot, 0f, 5f));
        }

        [Test]
        public void VoicesFreeWhenTheirEndTimePasses()
        {
            var budget = Create(1);
            budget.TryAcquire(Boom, 0f, 1f);
            Assert.AreEqual(VoiceDecision.BlockedByCap, budget.TryAcquire(Boom, 0.5f, 1f));
            Assert.AreEqual(VoiceDecision.Allowed, budget.TryAcquire(Boom, 1f, 1f));
        }

        [Test]
        public void BlockedAcquireDoesNotRestartCooldown()
        {
            var budget = Create(4);
            budget.TryAcquire(Shot, 0f, 1f);
            budget.TryAcquire(Shot, 0.05f, 1f);
            Assert.AreEqual(VoiceDecision.Allowed, budget.TryAcquire(Shot, 0.1f, 1f));
        }

        private static VoiceBudget Create(int globalCap)
        {
            var rules = new[]
            {
                new SoundRules(0.1f, 2, SoundRules.DefaultPitchJitter, 1),
                new SoundRules(0f, 3, SoundRules.DefaultPitchJitter, 1),
            };
            return new VoiceBudget(rules, globalCap);
        }
    }
}

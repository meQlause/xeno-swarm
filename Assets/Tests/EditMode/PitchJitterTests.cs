using ALS.Audio;
using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class PitchJitterTests
    {
        [Test]
        public void MiddleValueGivesNeutralPitch()
        {
            Assert.AreEqual(1f, new PitchJitter(new FixedRandom(0.5f)).Next(SoundRules.DefaultPitchJitter), 0.0001f);
        }

        [Test]
        public void LowestValueGivesMinusJitter()
        {
            Assert.AreEqual(0.94f, new PitchJitter(new FixedRandom(0f)).Next(SoundRules.DefaultPitchJitter), 0.0001f);
        }

        [Test]
        public void HighestValueApproachesPlusJitter()
        {
            Assert.AreEqual(1.06f, new PitchJitter(new FixedRandom(1f)).Next(SoundRules.DefaultPitchJitter), 0.0001f);
        }

        [Test]
        public void ZeroJitterIsAlwaysNeutral()
        {
            Assert.AreEqual(1f, new PitchJitter(new FixedRandom(0.9f)).Next(0f), 0.0001f);
        }

        private sealed class FixedRandom : IRandomSource
        {
            private readonly float _value;

            public FixedRandom(float value)
            {
                _value = value;
            }

            public float NextValue()
            {
                return _value;
            }
        }
    }
}

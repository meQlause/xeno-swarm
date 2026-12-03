using ALS.Core;

namespace ALS.Audio
{
    public class PitchJitter
    {
        private readonly IRandomSource _random;

        public PitchJitter(IRandomSource random)
        {
            _random = random;
        }

        public float Next(float jitter)
        {
            return 1f + (((_random.NextValue() * 2f) - 1f) * jitter);
        }
    }
}

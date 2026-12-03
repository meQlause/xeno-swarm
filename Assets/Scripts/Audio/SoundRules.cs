namespace ALS.Audio
{
    public readonly struct SoundRules
    {
        public const float DefaultPitchJitter = 0.06f;

        public SoundRules(float cooldown, int maxVoices, float pitchJitter, int variationCount)
        {
            Cooldown = cooldown;
            MaxVoices = maxVoices;
            PitchJitter = pitchJitter;
            VariationCount = variationCount;
        }

        public float Cooldown { get; }

        public int MaxVoices { get; }

        public float PitchJitter { get; }

        public int VariationCount { get; }
    }
}

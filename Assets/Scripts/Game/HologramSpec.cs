namespace ALS.Game
{
    public readonly struct HologramSpec
    {
        public HologramSpec(float seconds, float fadeSeconds, float ringSize, float sweepSeconds)
        {
            Seconds = seconds;
            FadeSeconds = fadeSeconds;
            RingSize = ringSize;
            SweepSeconds = sweepSeconds;
        }

        public float Seconds { get; }

        public float FadeSeconds { get; }

        public float RingSize { get; }

        public float SweepSeconds { get; }
    }
}

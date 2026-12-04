namespace ALS.Game
{
    public readonly struct HologramSpec
    {
        public HologramSpec(float seconds, float fadeSeconds, float ringSize)
        {
            Seconds = seconds;
            FadeSeconds = fadeSeconds;
            RingSize = ringSize;
        }

        public float Seconds { get; }

        public float FadeSeconds { get; }

        public float RingSize { get; }
    }
}

namespace ALS.Enemies
{
    public readonly struct WaveContext
    {
        public WaveContext(WaveSettings settings)
        {
            Rules = new WaveRules(settings);
            Director = new WaveDirector(Rules, settings);
        }

        public WaveDirector Director { get; }

        public WaveRules Rules { get; }
    }
}

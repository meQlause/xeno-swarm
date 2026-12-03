namespace ALS.Enemies
{
    public readonly struct WaveContext
    {
        public WaveContext(WaveDirector director, WaveRules rules)
        {
            Director = director;
            Rules = rules;
        }

        public WaveDirector Director { get; }

        public WaveRules Rules { get; }
    }
}

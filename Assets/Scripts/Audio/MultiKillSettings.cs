namespace ALS.Audio
{
    public readonly struct MultiKillSettings
    {
        public MultiKillSettings(int kills, float window)
        {
            Kills = kills;
            Window = window;
        }

        public static MultiKillSettings Default => new MultiKillSettings(5, 0.3f);

        public int Kills { get; }

        public float Window { get; }
    }
}

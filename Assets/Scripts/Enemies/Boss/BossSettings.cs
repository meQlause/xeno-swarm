namespace ALS.Enemies
{
    public readonly struct BossSettings
    {
        public BossSettings(float roarDuration, StompSettings stomp, RangedSettings ranged)
        {
            RoarDuration = roarDuration;
            Stomp = stomp;
            Ranged = ranged;
        }

        public static BossSettings Default =>
            new BossSettings(1.5f, new StompSettings(5f, 0.8f, 0.5f, 2.5f), new RangedSettings(3f, 0.6f, 0.8f));

        public float RoarDuration { get; }

        public StompSettings Stomp { get; }

        public RangedSettings Ranged { get; }
    }
}

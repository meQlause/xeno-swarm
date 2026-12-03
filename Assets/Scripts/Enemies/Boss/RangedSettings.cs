namespace ALS.Enemies
{
    public readonly struct RangedSettings
    {
        public RangedSettings(float interval, float spitDuration, float spawnDuration)
        {
            Interval = interval;
            SpitDuration = spitDuration;
            SpawnDuration = spawnDuration;
        }

        public float Interval { get; }

        public float SpitDuration { get; }

        public float SpawnDuration { get; }
    }
}

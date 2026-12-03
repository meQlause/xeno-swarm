namespace ALS.Enemies
{
    public readonly struct SpeedSettings
    {
        public SpeedSettings(float baseSpeed, float growth, float maxSpeed)
        {
            BaseSpeed = baseSpeed;
            Growth = growth;
            MaxSpeed = maxSpeed;
        }

        public float BaseSpeed { get; }

        public float Growth { get; }

        public float MaxSpeed { get; }
    }
}

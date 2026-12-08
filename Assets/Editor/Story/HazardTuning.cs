namespace ALS.Editor
{
    public readonly struct HazardTuning
    {
        public HazardTuning(int health, float radius, int damage, float seconds)
        {
            Health = health;
            Radius = radius;
            Damage = damage;
            Seconds = seconds;
            SlowScale = 1f;
        }

        private HazardTuning(HazardTuning source, float slowScale)
        {
            Health = source.Health;
            Radius = source.Radius;
            Damage = source.Damage;
            Seconds = source.Seconds;
            SlowScale = slowScale;
        }

        public int Health { get; }

        public float Radius { get; }

        public int Damage { get; }

        public float Seconds { get; }

        public float SlowScale { get; }

        public HazardTuning Slowed(float scale)
        {
            return new HazardTuning(this, scale);
        }
    }
}

namespace ALS.Player
{
    public readonly struct DodgeTiming
    {
        public DodgeTiming(float anticipation, float airborne, float landing, float cooldown)
        {
            Anticipation = anticipation;
            Airborne = airborne;
            Landing = landing;
            Cooldown = cooldown;
        }

        public float Anticipation { get; }

        public float Airborne { get; }

        public float Landing { get; }

        public float Cooldown { get; }
    }
}

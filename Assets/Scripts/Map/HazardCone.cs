namespace ALS.Map
{
    public readonly struct HazardCone
    {
        public HazardCone(float halfAngleDegrees, float range)
        {
            HalfAngleDegrees = halfAngleDegrees;
            Range = range;
        }

        public float HalfAngleDegrees { get; }

        public float Range { get; }
    }
}

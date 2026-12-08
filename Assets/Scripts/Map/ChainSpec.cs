namespace ALS.Map
{
    public readonly struct ChainSpec
    {
        public ChainSpec(int maxTargets, float hopRange)
        {
            MaxTargets = maxTargets;
            HopRange = hopRange;
        }

        public int MaxTargets { get; }

        public float HopRange { get; }
    }
}

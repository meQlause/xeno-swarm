namespace ALS.Core
{
    public readonly struct GhostTag
    {
        public GhostTag(GhostKind kind, GhostState state, int variant)
        {
            Kind = kind;
            State = state;
            Variant = variant;
        }

        public GhostKind Kind { get; }

        public GhostState State { get; }

        public int Variant { get; }
    }
}

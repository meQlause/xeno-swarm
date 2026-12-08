using UnityEngine;

namespace ALS.Feedback
{
    public readonly struct AmbientPlacement
    {
        public AmbientPlacement(Vector3 position, AmbientKind kind, int seed)
        {
            Position = position;
            Kind = kind;
            Seed = seed;
        }

        public Vector3 Position { get; }
        public AmbientKind Kind { get; }
        public int Seed { get; }
    }
}

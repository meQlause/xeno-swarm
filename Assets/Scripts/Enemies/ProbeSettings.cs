using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct ProbeSettings
    {
        public ProbeSettings(LayerMask mask, float lookAhead, float radius, float height)
        {
            Mask = mask;
            LookAhead = lookAhead;
            Radius = radius;
            Height = height;
        }

        public LayerMask Mask { get; }

        public float LookAhead { get; }

        public float Radius { get; }

        public float Height { get; }
    }
}

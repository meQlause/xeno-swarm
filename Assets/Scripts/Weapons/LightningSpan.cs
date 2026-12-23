using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct LightningSpan
    {
        public LightningSpan(Vector3 start, Vector3 end, float sway)
        {
            Start = start;
            End = end;
            Sway = sway;
        }

        public Vector3 Start { get; }

        public Vector3 End { get; }

        public float Sway { get; }
    }
}

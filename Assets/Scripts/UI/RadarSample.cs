using UnityEngine;

namespace ALS.UI
{
    public readonly struct RadarSample
    {
        public RadarSample(float distanceMeters, bool isInRange, Vector2 normalizedOffset, float rimAngleDegrees)
        {
            DistanceMeters = distanceMeters;
            IsInRange = isInRange;
            NormalizedOffset = normalizedOffset;
            RimAngleDegrees = rimAngleDegrees;
        }

        public static RadarSample None => new RadarSample(-1f, false, Vector2.zero, 0f);

        public float DistanceMeters { get; }

        public bool HasTarget => DistanceMeters >= 0f;

        public bool IsInRange { get; }

        public Vector2 NormalizedOffset { get; }

        public float RimAngleDegrees { get; }
    }
}

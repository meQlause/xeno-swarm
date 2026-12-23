using UnityEngine;

namespace ALS.Player
{
    public readonly struct LegAngles
    {
        public LegAngles(Vector3 thigh, float knee, float foot)
        {
            Thigh = thigh;
            Knee = knee;
            Foot = foot;
        }

        public Vector3 Thigh { get; }

        public float Knee { get; }

        public float Foot { get; }
    }
}

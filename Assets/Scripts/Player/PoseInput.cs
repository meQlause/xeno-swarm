using UnityEngine;

namespace ALS.Player
{
    public readonly struct PoseInput
    {
        public PoseInput(Vector3 localAcceleration, Vector3 localTravel, float yaw)
        {
            LocalAcceleration = localAcceleration;
            LocalTravel = localTravel;
            Yaw = yaw;
        }

        public Vector3 LocalAcceleration { get; }

        public Vector3 LocalTravel { get; }

        public float Yaw { get; }
    }
}

using UnityEngine;

namespace ALS.Player
{
    public readonly struct PoseInput
    {
        public PoseInput(Vector3 localAcceleration, float yaw)
        {
            LocalAcceleration = localAcceleration;
            Yaw = yaw;
        }

        public Vector3 LocalAcceleration { get; }

        public float Yaw { get; }
    }
}

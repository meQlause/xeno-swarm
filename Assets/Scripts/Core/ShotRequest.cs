using UnityEngine;

namespace ALS.Core
{
    public readonly struct ShotRequest
    {
        public ShotRequest(int weaponSlot, Vector3 origin, float yawDegrees)
        {
            WeaponSlot = weaponSlot;
            Origin = origin;
            YawDegrees = yawDegrees;
        }

        public int WeaponSlot { get; }

        public Vector3 Origin { get; }

        public float YawDegrees { get; }
    }
}

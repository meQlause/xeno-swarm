using UnityEngine;

namespace ALS.Core
{
    public readonly struct PodNotice
    {
        public PodNotice(bool isActive, int weaponIndex, Vector3 position)
        {
            IsActive = isActive;
            WeaponIndex = weaponIndex;
            Position = position;
        }

        public bool IsActive { get; }

        public int WeaponIndex { get; }

        public Vector3 Position { get; }
    }
}

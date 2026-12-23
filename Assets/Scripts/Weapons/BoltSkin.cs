using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct BoltSkin
    {
        public BoltSkin(string weaponId, Material trail)
        {
            WeaponId = weaponId;
            Trail = trail;
        }

        public BoltSkin(HeavyWeaponData weapon)
            : this(weapon.WeaponId, weapon.Look != null ? weapon.Look.Trail : null) { }

        public string WeaponId { get; }

        public Material Trail { get; }
    }
}

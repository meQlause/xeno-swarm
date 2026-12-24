using ALS.Weapons;

namespace ALS.Game
{
    public readonly struct WeaponGrip
    {
        public WeaponGrip(WeaponLoadout loadout, bool isReloading)
        {
            HeavyId = loadout.HeavyId;
            IsHeavyActive = loadout.IsHeavyActive;
            IsReloading = isReloading;
        }

        public string HeavyId { get; }

        public bool IsHeavyActive { get; }

        public bool IsReloading { get; }
    }
}

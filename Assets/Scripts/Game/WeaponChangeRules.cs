using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public static class WeaponChangeRules
    {
        public static WeaponChangeKind Resolve(WeaponGrip before, WeaponLoadout loadout)
        {
            if (!loadout.HasHeavy)
            {
                return WeaponChangeKind.None;
            }

            if (loadout.HeavyId != before.HeavyId)
            {
                return WeaponChangeKind.NewWeapon;
            }

            if (loadout.IsHeavyActive == before.IsHeavyActive)
            {
                return WeaponChangeKind.None;
            }

            var isLeftEmpty = before.IsHeavyActive ? loadout.IsEmpty : loadout.Pistol.IsEmpty;
            if (isLeftEmpty)
            {
                return WeaponChangeKind.OutOfAmmo;
            }

            return before.IsReloading ? WeaponChangeKind.ReloadStopped : WeaponChangeKind.Swapped;
        }
    }
}

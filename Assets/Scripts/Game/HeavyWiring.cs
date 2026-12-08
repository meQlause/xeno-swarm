using ALS.Core;
using ALS.Weapons;

namespace ALS.Game
{
    public static class HeavyWiring
    {
        public static void Bind(WeaponLoadout loadout, WeaponMount pistol, HeavyMount heavy, HeavyPresentation look)
        {
            loadout.ActiveChanged += () =>
            {
                pistol.IsSuppressed = loadout.IsHeavyActive;
                look.ShowActive(loadout);
            };
            pistol.Fired += () => look.PlayShot(WeaponIds.Pistol);
            pistol.ReloadStarted += look.PlayReload;
            if (pistol.Heat != null)
            {
                pistol.Heat.Overheated += () => look.SetOverheated(true);
                pistol.Heat.CooledDown += () => look.SetOverheated(false);
            }

            heavy.Fired += () => look.PlayShot(loadout.HeavyId);
            heavy.ReloadStarted += look.PlayReload;
            heavy.StateChanged += look.SetWeaponState;
            pistol.IsSuppressed = loadout.IsHeavyActive;
            look.ShowActive(loadout);
        }
    }
}

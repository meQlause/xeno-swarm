using ALS.Core;
using ALS.Player;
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

        public static void BindVisuals(WeaponLoadout loadout, WeaponMount pistol, PlayerVisuals visuals)
        {
            if (visuals == null)
            {
                return;
            }

            pistol.ReloadStartedWithDuration += visuals.BeginReload;
            pistol.ReloadCompleted += visuals.CancelReload;
            loadout.ActiveChanged += () =>
            {
                if (loadout.IsHeavyActive)
                {
                    visuals.CancelReload();
                }
            };
        }
    }
}

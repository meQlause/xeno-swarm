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
            pistol.ReloadStartedWithDuration += seconds => look.PlayReload(WeaponIds.Pistol, seconds);
            if (pistol.Heat != null)
            {
                pistol.Heat.Overheated += () => look.SetOverheated(true);
                pistol.Heat.CooledDown += () => look.SetOverheated(false);
            }

            heavy.Fired += () => look.PlayShot(loadout.HeavyId);
            heavy.ReloadStarted += () => look.PlayReload(loadout.HeavyId, heavy.ReloadSeconds);
            heavy.StateChanged += look.SetWeaponState;
            pistol.IsSuppressed = loadout.IsHeavyActive;
            look.ShowActive(loadout);
        }

        public static void BindVisuals(
            WeaponLoadout loadout,
            WeaponMount pistol,
            HeavyMount heavy,
            PlayerVisuals visuals
        )
        {
            if (visuals == null)
            {
                return;
            }

            ApplyHoldStyle(loadout, visuals);
            pistol.ReloadStartedWithDuration += duration => visuals.BeginReload(duration, WeaponReloadStyle.MagSwap);
            if (heavy != null)
            {
                heavy.ReloadStarted += () =>
                    visuals.BeginReload(
                        heavy.ReloadSeconds > 0f ? heavy.ReloadSeconds : 1.5f,
                        WeaponStanceMap.ReloadFor(loadout.HeavyId)
                    );
            }

            loadout.ActiveChanged += () =>
            {
                visuals.CancelReload();
                ApplyHoldStyle(loadout, visuals);
            };
        }

        private static void ApplyHoldStyle(WeaponLoadout loadout, PlayerVisuals visuals)
        {
            var activeId = loadout.IsHeavyActive ? loadout.HeavyId : WeaponIds.Pistol;
            visuals.SetHoldStyle(WeaponStanceMap.HoldFor(activeId));
        }
    }
}

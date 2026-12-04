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
            heavy.Fired += () => look.PlayShot(loadout.HeavyId);
            look.ShowActive(loadout);
        }
    }
}

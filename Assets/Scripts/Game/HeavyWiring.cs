using ALS.Audio;
using ALS.Weapons;

namespace ALS.Game
{
    public static class HeavyWiring
    {
        public static void Bind(WeaponLoadout loadout, WeaponMount pistol, HeavyMount heavy, SfxPlayer sfx)
        {
            loadout.ActiveChanged += () => pistol.IsSuppressed = loadout.IsHeavyActive;
            heavy.Fired += () => sfx.Play(SoundId.Shot);
        }
    }
}

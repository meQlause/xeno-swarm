using ALS.Core;

namespace ALS.Game
{
    public static class TrackScope
    {
        public static bool Applies(string trackWeaponId, UpgradeEffect effect, string activeId, string heavyId)
        {
            return trackWeaponId == activeId || (effect == UpgradeEffect.AmmoCapacity && trackWeaponId == heavyId);
        }
    }
}

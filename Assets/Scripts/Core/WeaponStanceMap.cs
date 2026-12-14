using System.Collections.Generic;

namespace ALS.Core
{
    public static class WeaponStanceMap
    {
        private static readonly Dictionary<string, WeaponHoldStyle> _holds = new Dictionary<string, WeaponHoldStyle>
        {
            ["rifle"] = WeaponHoldStyle.TwoHandRifle,
            ["shotgun"] = WeaponHoldStyle.TwoHandRifle,
            ["railgun"] = WeaponHoldStyle.TwoHandRifle,
            ["sawlauncher"] = WeaponHoldStyle.TwoHandRifle,
            ["minigun"] = WeaponHoldStyle.HipHeavy,
            ["flamer"] = WeaponHoldStyle.HipHeavy,
            ["cryo"] = WeaponHoldStyle.HipHeavy,
            ["launcher"] = WeaponHoldStyle.ShoulderMount,
            ["arcgun"] = WeaponHoldStyle.TechBraced,
            ["minelayer"] = WeaponHoldStyle.TechBraced,
            ["drone"] = WeaponHoldStyle.TechBraced,
        };

        private static readonly Dictionary<string, WeaponReloadStyle> _reloads = new Dictionary<
            string,
            WeaponReloadStyle
        >
        {
            ["shotgun"] = WeaponReloadStyle.PumpShell,
            ["flamer"] = WeaponReloadStyle.CanisterTwist,
            ["cryo"] = WeaponReloadStyle.CanisterTwist,
            ["arcgun"] = WeaponReloadStyle.CanisterTwist,
            ["minigun"] = WeaponReloadStyle.HeavyDrum,
            ["launcher"] = WeaponReloadStyle.HeavyDrum,
            ["minelayer"] = WeaponReloadStyle.TechPulse,
            ["drone"] = WeaponReloadStyle.TechPulse,
            ["blackhole"] = WeaponReloadStyle.TechPulse,
            ["railgun"] = WeaponReloadStyle.TechPulse,
        };

        public static WeaponHoldStyle HoldFor(string weaponId) =>
            weaponId != null && _holds.TryGetValue(weaponId, out var style) ? style : WeaponHoldStyle.OneHand;

        public static WeaponReloadStyle ReloadFor(string weaponId) =>
            weaponId != null && _reloads.TryGetValue(weaponId, out var style) ? style : WeaponReloadStyle.MagSwap;
    }
}

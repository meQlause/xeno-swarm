using UnityEngine;

namespace ALS.UI
{
    public static class WeaponChangeLook
    {
        private static readonly string[] _reasons =
        {
            string.Empty,
            "NOW USING",
            "RELOAD STOPPED",
            "NEW WEAPON",
            "OUT OF AMMO",
        };

        private static readonly Color[] _colors =
        {
            UiPalette.Cooling,
            UiPalette.Cooling,
            new Color32(255, 140, 41, 255),
            new Color32(255, 196, 64, 255),
            UiPalette.Overheat,
        };

        public static string ReasonFor(WeaponChangeKind kind) => _reasons[(int)kind];

        public static Color ColorFor(WeaponChangeKind kind) => _colors[(int)kind];
    }
}

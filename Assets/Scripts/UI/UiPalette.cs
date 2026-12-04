using ALS.Core;
using UnityEngine;

namespace ALS.UI
{
    public static class UiPalette
    {
        private static readonly Color[] _rarityColors =
        {
            Parse("9FB3B8"),
            Parse("3FA9FF"),
            Parse("C04BFF"),
            Parse("FFB21A"),
        };

        public static Color Crit { get; } = Parse("FF7A1A");
        public static Color Cooling { get; } = Parse("3EF6FF");
        public static Color Overheat { get; } = Parse("FF3B2F");
        public static Color Normal { get; } = Parse("E8F4F6");

        public static Color ForRarity(Rarity rarity)
        {
            return _rarityColors[(int)rarity];
        }

        private static Color Parse(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            return color;
        }
    }
}

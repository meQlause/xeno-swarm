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

        private static readonly Color[] _branchColors =
        {
            Parse("E8F4F6"),
            Parse("3EF6FF"),
            Parse("FF7A1A"),
            Parse("7BFF6A"),
            Parse("C04BFF"),
        };

        private static readonly float[] _stateFade = { 0.8f, 0.45f, 0f };

        public static Color Crit { get; } = Parse("FF7A1A");
        public static Color Cooling { get; } = Parse("3EF6FF");
        public static Color Overheat { get; } = Parse("FF3B2F");
        public static Color Locked { get; } = Parse("3A464A");
        public static Color Normal { get; } = Parse("E8F4F6");
        public static Color GlassTrack { get; } = new Color32(14, 24, 32, 220);

        public static Color ForRarity(Rarity rarity)
        {
            return _rarityColors[(int)rarity];
        }

        public static Color ForNode(SkillBranch branch, SkillState state)
        {
            var color = _branchColors[(int)branch];
            return Color.Lerp(color, Locked, _stateFade[(int)state]);
        }

        private static Color Parse(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            return color;
        }
    }
}

using TMPro;

namespace ALS.UI
{
    public static class TextFit
    {
        public static void OneLine(TMP_Text label, float minimumSize) =>
            Shrink(label, minimumSize, TextWrappingModes.NoWrap);

        public static void InsideBox(TMP_Text label, float minimumSize) =>
            Shrink(label, minimumSize, TextWrappingModes.Normal);

        private static void Shrink(TMP_Text label, float minimumSize, TextWrappingModes wrapping)
        {
            label.textWrappingMode = wrapping;
            label.fontSizeMin = minimumSize;
            label.fontSizeMax = label.fontSize;
            label.enableAutoSizing = true;
        }
    }
}

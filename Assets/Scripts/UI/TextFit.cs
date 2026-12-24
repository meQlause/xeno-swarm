using TMPro;

namespace ALS.UI
{
    public static class TextFit
    {
        public static void OneLine(TMP_Text label, float minimumSize)
        {
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.fontSizeMin = minimumSize;
            label.fontSizeMax = label.fontSize;
            label.enableAutoSizing = true;
        }
    }
}

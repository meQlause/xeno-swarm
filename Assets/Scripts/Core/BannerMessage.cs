using UnityEngine;

namespace ALS.Core
{
    public readonly struct BannerMessage
    {
        private const string Separator = ": ";
        private const float BaseSeconds = 1.3f;
        private const float SecondsPerLetter = 0.045f;
        private const int FreeLetters = 12;
        private const float LongestSeconds = 3.2f;
        private const float HurriedSeconds = 0.9f;
        private const float HurriedShare = 0.5f;

        private BannerMessage(string kicker, string title)
        {
            Kicker = kicker;
            Title = title;
        }

        public string Kicker { get; }

        public string Title { get; }

        public static BannerMessage Parse(string text)
        {
            if (SceneTitles.TrySplitLabel(text, out var chapter, out var place))
            {
                return new BannerMessage(chapter, place);
            }

            var split = text.IndexOf(Separator, System.StringComparison.Ordinal);
            return split < 0
                ? new BannerMessage(string.Empty, text)
                : new BannerMessage(text.Substring(0, split), text.Substring(split + Separator.Length));
        }

        public float HoldSeconds(bool isQueueWaiting)
        {
            var letters = Mathf.Max(0, Kicker.Length + Title.Length - FreeLetters);
            var seconds = Mathf.Min(LongestSeconds, BaseSeconds + (letters * SecondsPerLetter));
            return isQueueWaiting ? Mathf.Max(HurriedSeconds, seconds * HurriedShare) : seconds;
        }

        public bool IsSameAs(BannerMessage other) => Kicker == other.Kicker && Title == other.Title;
    }
}

using System;

namespace ALS.Core
{
    public static class CrawlRules
    {
        public static float Travel(float seconds, CrawlTiming timing) => Clamp(seconds / timing.CrawlSeconds);

        public static float Prone(float seconds, CrawlTiming timing)
        {
            var rise = Clamp((seconds - timing.CrawlSeconds) / timing.StandSeconds);
            return 1f - (rise * rise * (3f - (2f * rise)));
        }

        public static float Stroke(float seconds, CrawlTiming timing)
        {
            var isCrawling = seconds < timing.CrawlSeconds;
            return isCrawling ? (float)Math.Sin(seconds * timing.StrokesPerSecond * Math.PI * 2d) : 0f;
        }

        public static bool IsDone(float seconds, CrawlTiming timing)
        {
            return seconds >= timing.CrawlSeconds + timing.StandSeconds;
        }

        private static float Clamp(float ratio) => Math.Min(Math.Max(ratio, 0f), 1f);
    }
}

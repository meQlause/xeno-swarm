using System;

namespace ALS.Core
{
    public static class NarrationRules
    {
        public static float LineSeconds(string line, NarrationTiming timing)
        {
            var length = line?.Length ?? 0;
            var seconds = timing.BaseSeconds + (length * timing.SecondsPerCharacter);
            return Math.Min(Math.Max(seconds, timing.ShortestSeconds), timing.LongestSeconds);
        }

        public static float FocusScale(float offsetX, float offsetZ, float reach)
        {
            var distance = (float)Math.Sqrt((offsetX * offsetX) + (offsetZ * offsetZ));
            return distance <= reach ? 1f : reach / distance;
        }
    }
}

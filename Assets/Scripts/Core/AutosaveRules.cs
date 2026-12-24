using System;

namespace ALS.Core
{
    public static class AutosaveRules
    {
        private const string PickupPrefix = "pickup:";
        private const char PrefixMark = ':';

        public static bool IsMilestone(string id)
        {
            return id.IndexOf(PrefixMark) < 0 || id.StartsWith(PickupPrefix, StringComparison.Ordinal);
        }
    }
}

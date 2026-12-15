using System.Collections.Generic;

namespace ALS.Progression
{
    public static class UpgradeLookup
    {
        public const int NotFound = -1;

        public static int IndexOf(IReadOnlyList<UpgradeDefinition> definitions, string upgradeId)
        {
            for (var index = 0; index < definitions.Count; index++)
            {
                if (definitions[index].UpgradeId == upgradeId)
                {
                    return index;
                }
            }

            return NotFound;
        }
    }
}

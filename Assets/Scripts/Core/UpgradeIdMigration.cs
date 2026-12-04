using System.Collections.Generic;

namespace ALS.Core
{
    public static class UpgradeIdMigration
    {
        private static readonly Dictionary<string, string> _legacyToPistol = new Dictionary<string, string>
        {
            { "damage", WeaponIds.Pistol + ".damage" },
            { "fire_rate", WeaponIds.Pistol + ".fire_rate" },
            { "heat", WeaponIds.Pistol + ".heat" },
        };

        public static void Apply(StoryInventory inventory)
        {
            var owned = inventory.Upgrades;
            for (var index = 0; index < owned.Count; index++)
            {
                if (_legacyToPistol.TryGetValue(owned[index], out var migrated))
                {
                    owned[index] = migrated;
                }
            }
        }
    }
}

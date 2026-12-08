using System.Collections.Generic;
using ALS.Core;
using ALS.Weapons;

namespace ALS.Game
{
    public static class WeaponInfo
    {
        public static string Describe(StoryDefinitions defs, StoryLedgers ledgers, string weaponId)
        {
            var data = defs.Catalog.Find(weaponId);
            var signature = data == null ? defs.Catalog.PistolSignature : data.Signature;
            var state = IsSignatureUnlocked(defs, ledgers, weaponId) ? "UNLOCKED" : "LOCKED: max all 9 upgrades";
            var header = Header(ledgers.Loadout, data, weaponId);
            return header + "\nSIGNATURE " + signature.Title + " (" + state + ")\n" + signature.Description;
        }

        public static bool IsSignatureUnlocked(StoryDefinitions defs, StoryLedgers ledgers, string weaponId)
        {
            var ids = new List<string>();
            foreach (var track in defs.Tracks)
            {
                if (track.WeaponId == weaponId)
                {
                    ids.Add(track.TrackId);
                }
            }

            return ids.Count > 0 && ledgers.Upgrades.AreMaxed(ids);
        }

        private static string Header(WeaponLoadout loadout, HeavyWeaponData data, string weaponId)
        {
            if (weaponId == WeaponIds.Pistol)
            {
                var pistol = loadout.Pistol;
                return FormatAmmo(pistol.Magazine, pistol.MagazineSize, pistol.Reserve, pistol.MaxReserve);
            }

            if (weaponId == loadout.HeavyId)
            {
                return FormatAmmo(loadout.Magazine, loadout.MagazineSize, loadout.Reserve, loadout.MaxReserve);
            }

            return data == null ? string.Empty : "NOT EQUIPPED  MAGAZINE " + data.MagazineSize;
        }

        private static string FormatAmmo(int magazine, int magazineSize, int reserve, int maxReserve)
        {
            return "EQUIPPED  AMMO " + magazine + "/" + magazineSize + "  RESERVE " + reserve + "/" + maxReserve;
        }
    }
}

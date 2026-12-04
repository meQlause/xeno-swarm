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
            var header = weaponId == ledgers.Loadout.HeavyId ? AmmoLine(ledgers.Loadout) : Header(data);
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

        private static string AmmoLine(WeaponLoadout loadout)
        {
            return "EQUIPPED  AMMO "
                + loadout.Magazine
                + "/"
                + loadout.MagazineSize
                + "  RESERVE "
                + loadout.Reserve
                + "/"
                + loadout.MaxReserve;
        }

        private static string Header(HeavyWeaponData data)
        {
            return data == null ? "UNLIMITED AMMO, OVERHEATS" : "NOT EQUIPPED  MAGAZINE " + data.MagazineSize;
        }
    }
}

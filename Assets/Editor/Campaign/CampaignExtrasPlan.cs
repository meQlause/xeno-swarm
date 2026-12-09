using System;
using System.Collections.Generic;

namespace ALS.Editor.Campaign
{
    internal static class CampaignExtrasPlan
    {
        internal const string HazardFolder = "Assets/Prefabs/Map/Hazards/";
        internal const string LootFolder = "Assets/Prefabs/Progression/Loot/";
        internal const string CritterFolder = "Assets/Prefabs/Critters/";

        private static readonly int[] _goldenAreas = { 0, 4, 4, 4, 4, 4, 4, 4, 3 };
        private static readonly int[] _trapFirst = { 0, 2, 1, 1, 1, 1, 1, 1, 1 };
        private static readonly int[] _trapSecond = { 0, 4, 5, 5, 5, 5, 5, 5, 4 };
        private static readonly int[] _turretFirst = { 0, 2, 2, 2, 2, 2, 2, 2, 1 };
        private static readonly int[] _turretSecond = { 0, 6, 6, 6, 6, 6, 6, 6, 4 };
        private static readonly int[] _doorFirst = { 0, 1, 1, 1, 1, 1, 1, 1, 2 };
        private static readonly int[] _doorSecond = { 0, 5, 5, 5, 5, 5, 5, 5, 3 };
        private static readonly int[] _floodAreas = { 0, 0, 0, 0, 4, 4, 4, 4, 5 };

        [Flags]
        internal enum ExtraOption
        {
            None = 0,
            PreferWater = 1,
            PairedDoor = 2,
        }

        internal static bool UsesFlockFlyers(int chapter) => chapter is 1 or 2 or 3 or 4 or 6 or 8;

        internal static List<Entry> ForChapter(int chapter)
        {
            var entries = new List<Entry>();
            AddShared(entries, chapter);
            AddEarlyBiomes(entries, chapter);
            AddLateBiomes(entries, chapter);
            return entries;
        }

        private static void AddShared(List<Entry> entries, int chapter)
        {
            entries.Add(Loot(_goldenAreas[chapter], "GoldenCrate", "golden"));
            entries.Add(Loot(_trapFirst[chapter], "TrapCrate", "trap"));
            entries.Add(Loot(_trapSecond[chapter], "TrapCrate", "trap"));
            entries.Add(Hazard(_turretFirst[chapter], "RepairableTurret"));
            entries.Add(Hazard(_turretSecond[chapter], "RepairableTurret"));
            entries.Add(DoorPair(_doorFirst[chapter]));
            entries.Add(DoorPair(_doorSecond[chapter]));
            if (chapter >= 4)
            {
                entries.Add(Hazard(_floodAreas[chapter], "Floodlight"));
            }
        }

        private static void AddEarlyBiomes(List<Entry> entries, int chapter)
        {
            if (chapter == 2)
            {
                AddMany(entries, "FallingRock", new[] { 1, 2, 4 });
                AddMany(entries, "FragileBoardwalk", new[] { 3, 5 });
                return;
            }

            if (chapter == 3)
            {
                AddMany(entries, "BounceMushroom", new[] { 1, 3, 5 });
                AddMany(entries, "SporePod", new[] { 1, 2, 4, 6 });
                AddMany(entries, "HealingFruit", new[] { 2, 4, 6 });
                return;
            }

            if (chapter == 4)
            {
                AddMany(entries, "GlassCrystal", new[] { 1, 2, 4, 7 });
                AddMany(entries, "Quicksand", new[] { 1, 5 });
            }
        }

        private static void AddLateBiomes(List<Entry> entries, int chapter)
        {
            if (chapter == 5)
            {
                AddMany(entries, "GlowSac", new[] { 1, 3, 5, 8 });
                AddMany(entries, "FragileBoardwalk", new[] { 4, 6 });
                return;
            }

            if (chapter == 6)
            {
                AddMany(entries, "AcidPod", new[] { 1, 4, 7 });
                AddMany(entries, "CryoCanister", new[] { 2, 5, 8 });
                return;
            }

            if (chapter == 7)
            {
                AddWaterCapacitors(entries);
                AddMany(entries, "AlarmPanel", new[] { 4, 6 });
                return;
            }

            if (chapter == 8)
            {
                AddHiveBarriers(entries);
                AddMany(entries, "HealingFruit", new[] { 0, 2, 4 });
            }
        }

        private static void AddWaterCapacitors(List<Entry> entries)
        {
            for (var area = 1; area <= 3; area++)
            {
                entries.Add(new Entry(area, HazardFolder + "Capacitor.prefab", null, ExtraOption.PreferWater));
            }
        }

        private static void AddHiveBarriers(List<Entry> entries)
        {
            entries.Add(new Entry(2, HazardFolder + "HiveRootBarrier.prefab", "root", ExtraOption.None));
            entries.Add(new Entry(3, HazardFolder + "HiveRootBarrier.prefab", "root", ExtraOption.None));
            entries.Add(new Entry(5, HazardFolder + "HiveRootBarrier.prefab", "root", ExtraOption.None));
        }

        private static void AddMany(List<Entry> entries, string name, int[] areas)
        {
            foreach (var area in areas)
            {
                entries.Add(Hazard(area, name));
            }
        }

        private static Entry Hazard(int areaIndex, string name) =>
            new Entry(areaIndex, HazardFolder + name + ".prefab", null, ExtraOption.None);

        private static Entry Loot(int areaIndex, string name, string idPrefix) =>
            new Entry(areaIndex, LootFolder + name + ".prefab", idPrefix, ExtraOption.None);

        private static Entry DoorPair(int areaIndex) =>
            new Entry(areaIndex, HazardFolder + "PoweredDoor.prefab", null, ExtraOption.PairedDoor);

        internal readonly struct Entry
        {
            public Entry(int areaIndex, string prefabPath, string idPrefix, ExtraOption options)
            {
                AreaIndex = areaIndex;
                PrefabPath = prefabPath;
                IdPrefix = idPrefix;
                Options = options;
            }

            public int AreaIndex { get; }
            public string PrefabPath { get; }
            public string IdPrefix { get; }
            public ExtraOption Options { get; }
            public bool PreferWater => (Options & ExtraOption.PreferWater) != 0;
            public bool HasPairedDoor => (Options & ExtraOption.PairedDoor) != 0;
        }
    }
}

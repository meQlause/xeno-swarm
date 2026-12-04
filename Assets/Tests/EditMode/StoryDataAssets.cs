using System.Linq;
using ALS.Game;
using ALS.Progression;
using ALS.Weapons;
using UnityEditor;

namespace ALS.Tests.EditMode
{
    public static class StoryDataAssets
    {
        private const string Folder = "Assets/Data/Progression/Story/";

        public static SkillTree LoadTree()
        {
            return AssetDatabase.LoadAssetAtPath<SkillTree>(Folder + "SkillTree.asset");
        }

        public static WeaponCatalog LoadCatalog()
        {
            return AssetDatabase.LoadAssetAtPath<WeaponCatalog>("Assets/Data/Weapons/WeaponCatalog.asset");
        }

        public static WeaponUpgradeTrack[] LoadTracks()
        {
            return AssetDatabase
                .FindAssets("t:WeaponUpgradeTrack", new[] { Folder + "Upgrades" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<WeaponUpgradeTrack>(AssetDatabase.GUIDToAssetPath(guid)))
                .OrderBy(track => track.TrackId)
                .ToArray();
        }

        public static StoryDefinitions LoadDefinitions()
        {
            var economy = AssetDatabase.LoadAssetAtPath<StoryEconomyData>(Folder + "StoryEconomy.asset");
            return new StoryDefinitions(LoadTree(), LoadTracks(), economy, LoadCatalog());
        }
    }
}

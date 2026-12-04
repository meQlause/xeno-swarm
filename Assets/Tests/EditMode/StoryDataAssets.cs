using ALS.Game;
using ALS.Progression;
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

        public static StoryDefinitions LoadDefinitions()
        {
            var tracks = new[]
            {
                AssetDatabase.LoadAssetAtPath<WeaponUpgradeTrack>(Folder + "Upgrades/TrackPlasmaDamage.asset"),
                AssetDatabase.LoadAssetAtPath<WeaponUpgradeTrack>(Folder + "Upgrades/TrackCycleRate.asset"),
                AssetDatabase.LoadAssetAtPath<WeaponUpgradeTrack>(Folder + "Upgrades/TrackHeatSink.asset"),
            };
            var economy = AssetDatabase.LoadAssetAtPath<StoryEconomyData>(Folder + "StoryEconomy.asset");
            return new StoryDefinitions(LoadTree(), tracks, economy);
        }
    }
}

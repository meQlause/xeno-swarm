using ALS.Progression;

namespace ALS.Game
{
    public readonly struct StoryDefinitions
    {
        public StoryDefinitions(SkillTree tree, WeaponUpgradeTrack[] tracks, StoryEconomyData economy)
        {
            Tree = tree;
            Tracks = tracks;
            Economy = economy;
        }

        public SkillTree Tree { get; }

        public WeaponUpgradeTrack[] Tracks { get; }

        public StoryEconomyData Economy { get; }
    }
}

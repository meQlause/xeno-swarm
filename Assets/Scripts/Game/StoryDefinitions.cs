using ALS.Progression;
using ALS.Weapons;

namespace ALS.Game
{
    public readonly struct StoryDefinitions
    {
        public StoryDefinitions(
            SkillTree tree,
            WeaponUpgradeTrack[] tracks,
            StoryEconomyData economy,
            WeaponCatalog catalog
        )
        {
            Tree = tree;
            Tracks = tracks;
            Economy = economy;
            Catalog = catalog;
        }

        public SkillTree Tree { get; }

        public WeaponUpgradeTrack[] Tracks { get; }

        public StoryEconomyData Economy { get; }

        public WeaponCatalog Catalog { get; }
    }
}

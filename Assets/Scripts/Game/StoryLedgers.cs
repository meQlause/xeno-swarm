using ALS.Core;
using ALS.Progression;
using ALS.Weapons;

namespace ALS.Game
{
    public readonly struct StoryLedgers
    {
        public StoryLedgers(StoryDefinitions defs, StoryInventory inventory)
        {
            Inventory = inventory;
            Wallet = new Wallet(inventory);
            Skills = new SkillLedger(defs.Tree.ToGraph(), inventory, Wallet);
            var tracks = new UpgradeTrackDef[defs.Tracks.Length];
            for (var index = 0; index < tracks.Length; index++)
            {
                tracks[index] = defs.Tracks[index].ToDef();
            }

            Upgrades = new UpgradeLedger(tracks, inventory, Wallet);
            Medkits = new MedkitStock(inventory, Wallet, defs.Economy.MedkitMax, defs.Economy.MedkitPrice);
            Loadout = new WeaponLoadout(inventory);
            Shop = new WeaponShop(defs.Catalog, inventory, Wallet, Loadout);
        }

        public StoryInventory Inventory { get; }

        public Wallet Wallet { get; }

        public SkillLedger Skills { get; }

        public UpgradeLedger Upgrades { get; }

        public MedkitStock Medkits { get; }
        public WeaponLoadout Loadout { get; }

        public WeaponShop Shop { get; }
    }
}

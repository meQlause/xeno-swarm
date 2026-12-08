using ALS.Core;

namespace ALS.Map
{
    public readonly struct LootDrop
    {
        public LootDrop(int scrap, bool hasMedkit, bool hasAmmo)
            : this(scrap, hasMedkit, hasAmmo, default) { }

        private LootDrop(int scrap, bool hasMedkit, bool hasAmmo, ItemDrop item)
        {
            Scrap = scrap;
            HasMedkit = hasMedkit;
            HasAmmo = hasAmmo;
            Item = item;
            Ember = 0;
            TrapCrawlers = 0;
        }

        private LootDrop(LootDrop basis, int ember, int trapCrawlers)
        {
            Scrap = basis.Scrap;
            HasMedkit = basis.HasMedkit;
            HasAmmo = basis.HasAmmo;
            Item = basis.Item;
            Ember = ember;
            TrapCrawlers = trapCrawlers;
        }

        public int Scrap { get; }

        public bool HasMedkit { get; }

        public bool HasAmmo { get; }

        public ItemDrop Item { get; }

        public int Ember { get; }

        public int TrapCrawlers { get; }

        public LootDrop WithExtras(ItemDrop item, int ember, int trapCrawlers)
        {
            return new LootDrop(new LootDrop(Scrap, HasMedkit, HasAmmo, item), ember, trapCrawlers);
        }
    }
}

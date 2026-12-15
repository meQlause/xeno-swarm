namespace ALS.Core
{
    public readonly struct WeaponOffer
    {
        private const int NoWeapon = -1;

        public WeaponOffer(int catalogIndex, int rarity)
        {
            CatalogIndex = catalogIndex;
            Rarity = rarity;
        }

        public static WeaponOffer None => new WeaponOffer(NoWeapon, 0);

        public int CatalogIndex { get; }

        public int Rarity { get; }

        public bool IsOffered => CatalogIndex != NoWeapon;
    }
}

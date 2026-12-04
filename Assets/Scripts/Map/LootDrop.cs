namespace ALS.Map
{
    public readonly struct LootDrop
    {
        public LootDrop(int scrap, bool hasMedkit, bool hasAmmo)
        {
            Scrap = scrap;
            HasMedkit = hasMedkit;
            HasAmmo = hasAmmo;
        }

        public int Scrap { get; }

        public bool HasMedkit { get; }

        public bool HasAmmo { get; }
    }
}

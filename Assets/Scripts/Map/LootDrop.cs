namespace ALS.Map
{
    public readonly struct LootDrop
    {
        public LootDrop(int scrap, bool hasMedkit)
        {
            Scrap = scrap;
            HasMedkit = hasMedkit;
        }

        public int Scrap { get; }

        public bool HasMedkit { get; }
    }
}

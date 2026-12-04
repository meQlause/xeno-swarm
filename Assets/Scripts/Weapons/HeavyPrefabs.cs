namespace ALS.Weapons
{
    public readonly struct HeavyPrefabs
    {
        public HeavyPrefabs(PlasmaBolt bolt, PlasmaGrenade grenade)
        {
            Bolt = bolt;
            Grenade = grenade;
        }

        public PlasmaBolt Bolt { get; }

        public PlasmaGrenade Grenade { get; }
    }
}

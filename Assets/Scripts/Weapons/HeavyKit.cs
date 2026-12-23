namespace ALS.Weapons
{
    public readonly struct HeavyKit
    {
        public HeavyKit(HeavyPrefabs prefabs, HeavyEffects effects, int poolSize)
        {
            Prefabs = prefabs;
            Effects = effects;
            PoolSize = poolSize;
        }

        public HeavyPrefabs Prefabs { get; }

        public HeavyEffects Effects { get; }

        public int PoolSize { get; }
    }
}

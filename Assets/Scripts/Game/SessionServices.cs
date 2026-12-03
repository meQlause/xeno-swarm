using ALS.Core;

namespace ALS.Game
{
    public readonly struct SessionServices
    {
        public SessionServices(StatModifiers stats, IRandomSource random, ISpawner spawner)
        {
            Stats = stats;
            Random = random;
            Spawner = spawner;
        }

        public StatModifiers Stats { get; }

        public IRandomSource Random { get; }

        public ISpawner Spawner { get; }
    }
}

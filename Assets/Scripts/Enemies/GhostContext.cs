using ALS.Core;
using ALS.Navigation;

namespace ALS.Enemies
{
    internal readonly struct GhostContext
    {
        internal GhostContext(EnemyData data, GhostSettings settings, FlowLayer flow, ISpawner spawner)
        {
            Data = data;
            Settings = settings;
            Flow = flow;
            Spawner = spawner;
        }

        internal EnemyData Data { get; }

        internal GhostSettings Settings { get; }

        internal FlowLayer Flow { get; }

        internal ISpawner Spawner { get; }
    }
}

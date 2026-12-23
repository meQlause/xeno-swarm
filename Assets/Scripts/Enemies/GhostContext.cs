using ALS.Core;
using ALS.Navigation;

namespace ALS.Enemies
{
    internal readonly struct GhostContext
    {
        internal GhostContext(
            EnemyData data,
            GhostSettings settings,
            FlowLayer flow,
            (ISpawner Spawner, AlienWorld World) crawlers
        )
        {
            Data = data;
            Settings = settings;
            Flow = flow;
            Spawner = crawlers.Spawner;
            World = crawlers.World;
        }

        internal EnemyData Data { get; }

        internal GhostSettings Settings { get; }

        internal FlowLayer Flow { get; }

        internal ISpawner Spawner { get; }

        internal AlienWorld World { get; }
    }
}

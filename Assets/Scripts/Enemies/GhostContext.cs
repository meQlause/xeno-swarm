using System;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    internal readonly struct GhostContext
    {
        internal GhostContext(
            EnemyData data,
            GhostSettings settings,
            FlowLayer flow,
            (ISpawner Spawner, AlienWorld World, Action<Vector3, Vector3> FireAcid) crawlers
        )
        {
            Data = data;
            Settings = settings;
            Flow = flow;
            Spawner = crawlers.Spawner;
            World = crawlers.World;
            FireAcid = crawlers.FireAcid;
        }

        internal EnemyData Data { get; }

        internal GhostSettings Settings { get; }

        internal FlowLayer Flow { get; }

        internal ISpawner Spawner { get; }

        internal AlienWorld World { get; }

        internal Action<Vector3, Vector3> FireAcid { get; }
    }
}

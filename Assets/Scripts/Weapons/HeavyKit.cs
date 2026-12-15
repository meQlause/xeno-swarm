using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct HeavyKit
    {
        public HeavyKit(HeavyPrefabs prefabs, ParticleSystem hitEffect, ParticleSystem blastEffect, int poolSize)
        {
            Prefabs = prefabs;
            HitEffect = hitEffect;
            BlastEffect = blastEffect;
            PoolSize = poolSize;
        }

        public HeavyPrefabs Prefabs { get; }

        public ParticleSystem HitEffect { get; }

        public ParticleSystem BlastEffect { get; }

        public int PoolSize { get; }
    }
}

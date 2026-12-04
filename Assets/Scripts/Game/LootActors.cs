using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using UnityEngine;

namespace ALS.Game
{
    public readonly struct LootActors
    {
        public LootActors(Transform player, IDamageable victim, IRandomSource random, BurrowSpawner burrows)
        {
            Player = player;
            Victim = victim;
            Random = random;
            Burrows = burrows;
        }

        public Transform Player { get; }

        public IDamageable Victim { get; }

        public IRandomSource Random { get; }

        public BurrowSpawner Burrows { get; }
    }
}

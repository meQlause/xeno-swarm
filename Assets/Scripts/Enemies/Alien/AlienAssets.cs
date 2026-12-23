using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct AlienAssets
    {
        public AlienAssets(GameObject tell, ISpawner spawner)
        {
            Tell = tell;
            Spawner = spawner;
        }

        public GameObject Tell { get; }

        public ISpawner Spawner { get; }
    }
}

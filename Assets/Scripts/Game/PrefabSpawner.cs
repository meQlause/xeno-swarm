using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public class PrefabSpawner : ISpawner
    {
        public TAsset Spawn<TAsset>(TAsset prefab)
            where TAsset : Object
        {
            return Object.Instantiate(prefab);
        }
    }
}

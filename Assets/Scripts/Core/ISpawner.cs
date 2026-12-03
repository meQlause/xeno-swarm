using UnityEngine;

namespace ALS.Core
{
    public interface ISpawner
    {
        TAsset Spawn<TAsset>(TAsset prefab)
            where TAsset : Object;
    }
}

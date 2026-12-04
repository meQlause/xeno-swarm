using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class LobFire : IHeavyFire
    {
        private readonly ObjectPool<PlasmaGrenade> _pool;

        public LobFire(HeavyWeaponData data, PlasmaGrenade prefab, FireContext context)
        {
            _pool = new ObjectPool<PlasmaGrenade>(
                () => Create(data, prefab, context),
                grenade => grenade.gameObject.SetActive(true),
                grenade => grenade.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                data.Bolt.PoolSize,
                data.Bolt.PoolSize
            );
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _pool.Get().Launch(origin, aim, shooter);
        }

        private PlasmaGrenade Create(HeavyWeaponData data, PlasmaGrenade prefab, FireContext context)
        {
            var grenade = context.Spawner.Spawn(prefab);
            grenade.Initialize(data, context, spent => _pool.Release(spent));
            return grenade;
        }
    }
}

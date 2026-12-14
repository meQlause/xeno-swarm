using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class BoltPool
    {
        private readonly ObjectPool<PlasmaBolt> _pool;

        public BoltPool(PlasmaBolt prefab, WeaponData data, FireContext context, string weaponId = "pistol")
        {
            _pool = new ObjectPool<PlasmaBolt>(
                () => Create(prefab, data, context, weaponId),
                bolt => bolt.gameObject.SetActive(true),
                bolt => bolt.gameObject.SetActive(false),
                ALS.Core.PooledObjects.Destroy,
                false,
                data.PoolSize,
                data.PoolSize
            );
        }

        public void Launch(Vector3 origin, Vector3 direction, Transform shooter)
        {
            Launch(origin, direction, shooter, SignatureMod.None);
        }

        public void Launch(Vector3 origin, Vector3 direction, Transform shooter, SignatureMod mod)
        {
            var bolt = _pool.Get();
            bolt.SetSignature(mod, false);
            bolt.Launch(origin, direction, shooter);
        }

        private PlasmaBolt Create(PlasmaBolt prefab, WeaponData data, FireContext context, string weaponId)
        {
            var bolt = context.Spawner.Spawn(prefab);
            bolt.Initialize(data, context.Services, context.HitEffects, spent => _pool.Release(spent));
            bolt.ApplyStyle(weaponId);
            return bolt;
        }
    }
}

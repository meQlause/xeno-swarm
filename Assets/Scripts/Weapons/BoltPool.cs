using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class BoltPool
    {
        private readonly WeaponData _data;
        private readonly FireContext _context;
        private readonly BoltSkin _skin;
        private readonly ObjectPool<PlasmaBolt> _pool;

        public BoltPool(PlasmaBolt prefab, WeaponData data, FireContext context, BoltSkin skin)
        {
            _data = data;
            _context = context;
            _skin = skin;
            _pool = new ObjectPool<PlasmaBolt>(
                () => Create(prefab),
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

        private PlasmaBolt Create(PlasmaBolt prefab)
        {
            var bolt = _context.Spawner.Spawn(prefab);
            bolt.Initialize(_data, _context.Services, _context.Effects, spent => _pool.Release(spent));
            bolt.ApplyStyle(_skin.WeaponId, _skin.Trail);
            return bolt;
        }
    }
}

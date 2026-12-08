using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class SawFire : IHeavyFire
    {
        private readonly ObjectPool<SawProjectile> _pool;

        public SawFire(HeavyWeaponData data, FireContext context)
        {
            var size = Mathf.Max(4, data.Bolt.PoolSize);
            _pool = new ObjectPool<SawProjectile>(
                () => Create(data, context),
                saw => saw.gameObject.SetActive(true),
                saw => saw.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                size,
                size
            );
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _pool.Get().Launch(origin, aim, shooter);
        }

        private SawProjectile Create(HeavyWeaponData data, FireContext context)
        {
            var saw = new GameObject("SawProjectile", typeof(SawProjectile)).GetComponent<SawProjectile>();
            saw.Initialize(data, context, spent => _pool.Release(spent));
            return saw;
        }
    }
}

using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class VortexFire : IHeavyFire, IHeavyTicker
    {
        private readonly HeavyWeaponData _data;
        private readonly FireContext _context;
        private readonly ObjectPool<VortexField> _pool;
        private readonly List<VortexField> _active = new List<VortexField>();

        public VortexFire(HeavyWeaponData data, FireContext context)
        {
            _data = data;
            _context = context;
            var size = Mathf.Max(4, data.Bolt.PoolSize);
            _pool = new ObjectPool<VortexField>(
                Create,
                vortex => vortex.gameObject.SetActive(true),
                vortex => vortex.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                size,
                size
            );
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            var vortex = _pool.Get();
            vortex.Launch(origin, aim, shooter);
            _active.Add(vortex);
        }

        public void Tick(float deltaTime)
        {
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                if (_active[index].Tick(deltaTime))
                {
                    _active.RemoveAt(index);
                }
            }
        }

        private VortexField Create()
        {
            var vortex = new GameObject("VortexField", typeof(VortexField)).GetComponent<VortexField>();
            vortex.Initialize(_data, _context, spent => _pool.Release(spent));
            return vortex;
        }
    }
}

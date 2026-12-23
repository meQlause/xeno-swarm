using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class DroneFire : IHeavyFire, IHeavyTicker
    {
        private const int MaxActiveDrones = 2;

        private readonly HeavyWeaponData _data;
        private readonly BoltPool _bolts;
        private readonly ISpawner _spawner;
        private readonly ObjectPool<CompanionDroneUnit> _pool;
        private readonly List<CompanionDroneUnit> _active = new List<CompanionDroneUnit>(MaxActiveDrones);

        public DroneFire(HeavyWeaponData data, PlasmaBolt boltPrefab, FireContext context)
        {
            _data = data;
            _bolts = new BoltPool(boltPrefab, data.Bolt, context, new BoltSkin(data));
            _spawner = context.Spawner;
            var size = MaxActiveDrones + 1;
            _pool = new ObjectPool<CompanionDroneUnit>(
                Create,
                drone => drone.gameObject.SetActive(true),
                drone => drone.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                size,
                size
            );
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            if (shooter == null)
            {
                return;
            }

            while (_active.Count >= MaxActiveDrones)
            {
                var oldest = _active[0];
                _active.RemoveAt(0);
                oldest.Recall();
            }

            var drone = _pool.Get();
            drone.Deploy(shooter, _active.Count * Mathf.PI);
            _active.Add(drone);
        }

        public void Tick(float deltaTime)
        {
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                if (!_active[index].Tick(deltaTime))
                {
                    _active.RemoveAt(index);
                }
            }
        }

        private CompanionDroneUnit Create()
        {
            var drone = new GameObject("CompanionDrone", typeof(CompanionDroneUnit)).GetComponent<CompanionDroneUnit>();
            drone.Initialize(_data, _bolts, _spawner, spent => _pool.Release(spent));
            return drone;
        }
    }
}

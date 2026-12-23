using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class LightningPool
    {
        private const float LeapHeight = 0.7f;

        private readonly ObjectPool<LightningArc> _pool;
        private Vector3 _tip;

        public LightningPool(LightningArc prefab, int size, ISpawner spawner)
        {
            _pool = new ObjectPool<LightningArc>(
                () => Create(prefab, spawner),
                arc => arc.gameObject.SetActive(true),
                arc => arc.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                size,
                size
            );
        }

        public void StartAt(Vector3 point)
        {
            _tip = point;
        }

        public void Strike(Vector3 end)
        {
            _pool.Get().Show(_tip, end);
            _tip = end;
        }

        public void Leap(Vector3 feet)
        {
            Strike(feet + (Vector3.up * LeapHeight));
        }

        private LightningArc Create(LightningArc prefab, ISpawner spawner)
        {
            var arc = spawner.Spawn(prefab);
            arc.Initialize(spent => _pool.Release(spent));
            return arc;
        }
    }
}

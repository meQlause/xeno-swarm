using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Enemies
{
    public class AcidSpitter
    {
        private readonly BossSpitData _data;
        private readonly BossContext _context;
        private readonly ObjectPool<AcidGlob> _pool;
        private readonly Vector3[] _directions;

        public AcidSpitter(BossSpitData data, BossContext context, AcidGlob prefab, ISpawner spawner)
        {
            _data = data;
            _context = context;
            _directions = new Vector3[data.Count];
            var body = data.Projectile != null ? data.Projectile : prefab;
            _pool = new ObjectPool<AcidGlob>(
                () => Create(body, spawner),
                glob => glob.gameObject.SetActive(true),
                glob => glob.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                data.PoolSize,
                data.PoolSize
            );
        }

        public void Fire(Vector3 origin, Vector3 forward)
        {
            SpitFan.Fill(_directions, forward, _data.FanAngle);
            for (var index = 0; index < _directions.Length; index++)
            {
                _pool.Get().Launch(origin, _directions[index]);
            }
        }

        private AcidGlob Create(AcidGlob prefab, ISpawner spawner)
        {
            var glob = spawner.Spawn(prefab);
            glob.Initialize(_data, _context, spent => _pool.Release(spent));
            return glob;
        }
    }
}

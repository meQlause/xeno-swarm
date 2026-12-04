using System;
using ALS.Combat;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    public class BossSpawner : MonoBehaviour
    {
        [SerializeField]
        private BossData _data;

        [SerializeField]
        private FlowFieldService _flow;

        [SerializeField]
        private BossController _bossPrefab;

        [SerializeField]
        private ParticleSystem _stompPrefab;

        [SerializeField]
        private ParticleSystem _deathPrefab;

        [SerializeField]
        private ParticleSystem _gibsPrefab;

        [SerializeField]
        private ParticleSystem _acidHitPrefab;

        private WaveContext _waves;
        private BurrowSpawner _burrows;
        private BossContext _context;
        private ISpawner _spawner;
        private BossController _boss;
        private BossEffects _effects;
        private Vector3[] _ring;

        public event Action<string> Spawned;

        public event Action<BossController> Created;

        public event Action<float> HealthChanged;

        public event Action Stomped;

        public event Action<DamageInfo> Damaged;

        public event Action<Vector3, int> Died;

        public void Bind(WaveContext waves, BurrowSpawner burrows, Transform target, ISpawner spawner)
        {
            _waves = waves;
            _burrows = burrows;
            _spawner = spawner;
            _effects = new BossEffects(
                CreatePool(_stompPrefab),
                CreatePool(_deathPrefab),
                CreatePool(_gibsPrefab),
                CreatePool(_acidHitPrefab)
            );
            _context = new BossContext(target, target.GetComponent<IDamageable>(), _effects);
            _ring = new Vector3[_data.SummonCount];
            burrows.BossEmerged += Emerge;
        }

        private void Update()
        {
            _effects.Recycle();
        }

        private EffectPool CreatePool(ParticleSystem prefab)
        {
            return new EffectPool(prefab, _data.EffectPoolSize, _spawner);
        }

        private void Emerge(Vector3 position)
        {
            if (_boss == null)
            {
                _boss = CreateBoss();
            }

            _boss.Activate(position, Mathf.RoundToInt(_waves.Rules.BossHp(_waves.Director.Wave)));
            Spawned?.Invoke(_data.DisplayName);
        }

        private BossController CreateBoss()
        {
            var boss = _spawner.Spawn(_bossPrefab);
            boss.Initialize(_data, _context, _flow.BossLayer, _spawner);
            boss.Summoned += SummonCrawlers;
            boss.Damaged += RaiseDamaged;
            boss.Stomped += RaiseStomped;
            boss.Died += OnDied;
            Created?.Invoke(boss);
            boss.Health.Changed += OnHealthChanged;
            return boss;
        }

        private void SummonCrawlers(Vector3 center)
        {
            _waves.Director.AddEnemies(_ring.Length);
            SpawnRing.Fill(_ring, center, _data.SummonRadius);
            for (var index = 0; index < _ring.Length; index++)
            {
                _burrows.SpawnAt(_ring[index]);
            }
        }

        private void RaiseStomped()
        {
            Stomped?.Invoke();
        }

        private void RaiseDamaged(DamageInfo info)
        {
            Damaged?.Invoke(info);
        }

        private void OnHealthChanged(int current, int max)
        {
            HealthChanged?.Invoke(current / (float)max);
        }

        private void OnDied(Vector3 position)
        {
            _waves.Director.NotifyKilled();
            Died?.Invoke(position, _data.OrbCount);
        }
    }
}

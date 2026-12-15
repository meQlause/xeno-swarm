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

        [SerializeField]
        private GameObject _storyModel;

        [SerializeField]
        private RuntimeAnimatorController _storyAnimator;

        [SerializeField]
        private GameObject[] _waveBossModels;

        [SerializeField]
        private RuntimeAnimatorController[] _waveBossOverrides;

        [SerializeField]
        private string[] _waveBossNames;

        private WaveContext _waves;
        private BurrowSpawner _burrows;
        private BossContext _context;
        private ISpawner _spawner;
        private BossController _boss;
        private BossEffects _effects;
        private AcidSpitter _chapterAcid;
        private Vector3[] _ring;
        private bool _isStoryBoss;
        private int _waveBossIndex;

        public event Action<string> Spawned;
        public event Action<BossController> Created;
        public event Action<float> HealthChanged;
        public event Action Stomped;
        public event Action<DamageInfo> Damaged;
        public event Action<Vector3, int> Died;

        public BossController Active => _boss;

        public void Bind(WaveContext waves, BurrowSpawner burrows, PlayerTargets targets, ISpawner spawner)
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
            _context = new BossContext(targets, _effects);
            _ring = new Vector3[_data.SummonCount];
            burrows.BossEmerged += Emerge;
        }

        public void StartStoryBoss(Vector3 position, string title, int health)
        {
            _isStoryBoss = true;
            Activate(position, title, health);
        }

        public void FireChapterAcid(Vector3 origin, Vector3 heading)
        {
            _chapterAcid ??= new AcidSpitter(BossSpitData.ForSpitter(), _context, _bossPrefab.Projectile, _spawner);
            _chapterAcid.Fire(origin, heading);
        }

        public void ResetStoryBoss()
        {
            if (_isStoryBoss && _boss != null)
            {
                _boss.gameObject.SetActive(false);
            }
        }

        public BossController ShowGhost(int wave, Vector3 position)
        {
            EmergeAt(wave, position);
            _boss.EnterGhostMode();
            return _boss;
        }

        public bool TryGetActivePosition(out Vector3 position)
        {
            if (_boss != null && _boss.IsAlive)
            {
                position = _boss.transform.position;
                return true;
            }

            position = default;
            return false;
        }

        private static TItem ElementAt<TItem>(TItem[] items, int index) =>
            items != null && items.Length > 0 ? items[index % items.Length] : default;

        private void Update() => _effects.Recycle();

        private EffectPool CreatePool(ParticleSystem prefab) => new EffectPool(prefab, _data.EffectPoolSize, _spawner);

        private void Emerge(Vector3 position) => EmergeAt(_waves.Director.Wave, position);

        private void EmergeAt(int wave, Vector3 position)
        {
            _isStoryBoss = false;
            _waveBossIndex = WaveComposition.BossIndexForWave(wave);
            var customTitle = ElementAt(_waveBossNames, _waveBossIndex);
            var title = string.IsNullOrEmpty(customTitle) ? _data.DisplayName : customTitle;
            Activate(position, title, Mathf.RoundToInt(_waves.Rules.BossHp(wave)));
        }

        private void Activate(Vector3 position, string title, int health)
        {
            _boss ??= CreateBoss();
            ApplyAppearance();
            _boss.Activate(position, health);
            Spawned?.Invoke(title);
        }

        private void ApplyAppearance()
        {
            var model = _isStoryBoss ? _storyModel : ElementAt(_waveBossModels, _waveBossIndex);
            var animator = _isStoryBoss ? _storyAnimator : ElementAt(_waveBossOverrides, _waveBossIndex);
            var hasWaveModels = _waveBossModels != null && _waveBossModels.Length > 0;
            if (_isStoryBoss ? model != null : hasWaveModels)
            {
                _boss.SetAppearance(model, animator, _spawner);
            }
        }

        private BossController CreateBoss()
        {
            var boss = _spawner.Spawn(_bossPrefab);
            boss.Initialize(_data, _context, _flow.BossLayer, _spawner);
            boss.Summoned += SummonCrawlers;
            boss.Damaged += info => Damaged?.Invoke(info);
            boss.Stomped += () => Stomped?.Invoke();
            boss.Died += OnDied;
            Created?.Invoke(boss);
            boss.Health.Changed += (current, max) => HealthChanged?.Invoke(current / (float)max);
            return boss;
        }

        private void SummonCrawlers(Vector3 center)
        {
            if (!_isStoryBoss)
            {
                _waves.Director.AddEnemies(_ring.Length);
            }

            SpawnRing.Fill(_ring, center, _data.SummonRadius);
            for (var index = 0; index < _ring.Length; index++)
            {
                _burrows.SpawnAt(_ring[index]);
            }
        }

        private void OnDied(Vector3 position)
        {
            if (!_isStoryBoss)
            {
                _waves.Director.NotifyKilled();
            }

            Died?.Invoke(position, _data.OrbCount);
        }
    }
}

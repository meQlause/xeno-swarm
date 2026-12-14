using System;
using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Enemies
{
    public class BurrowSpawner : MonoBehaviour
    {
        private const int BossBurrowIndex = 0;
        private readonly IRandomSource _random = new UnityRandomSource();
        private readonly List<CrawlerController> _live = new List<CrawlerController>();
        private readonly List<StoryEnemyKind> _waveQueue = new List<StoryEnemyKind>();

        [SerializeField]
        private EnemyData _data;

        [SerializeField]
        private FlowFieldService _flow;

        [SerializeField]
        private CrawlerController _crawlerPrefab;

        [SerializeField]
        private ParticleSystem _deathEffectPrefab;

        [SerializeField]
        private ParticleSystem _gibsPrefab;

        [SerializeField]
        private ParticleSystem _rumblePrefab;

        [SerializeField]
        private BurrowPoint[] _burrows;

        [SerializeField]
        private GameObject[] _chapterModels;

        private WaveDirector _director;
        private WaveRules _rules;
        private ObjectPool<CrawlerController> _crawlers;
        private EffectPool _deathEffects;
        private EffectPool _gibs;
        private BurrowRumbles _rumbles;
        private ISpawner _spawner;
        private float _bossTimer;
        private int _waveCursor;

        public event Action<DamageInfo> CrawlerDamaged;
        public event Action<Vector3> CrawlerDied;
        public event Action<Vector3, DamageKind, bool> CrawlerDiedWithKind;
        public event Action<Vector3> CrawlerAttacked;
        public event Action<CrawlerController> CrawlerCreated;
        public event Action<CrawlerController> CrawlerDefeated;
        public event Action<Vector3> BossEmerged;
        public event Action<Vector3> RumbleStarted;

        public int SpawnCapacity => Mathf.Max(0, _rules.AliveCap - _live.Count);

        public void Bind(WaveContext waves, Transform target, ISpawner spawner, Action<Vector3, Vector3> fireAcid)
        {
            _director = waves.Director;
            _rules = waves.Rules;
            _spawner = spawner;
            _deathEffects = new EffectPool(_deathEffectPrefab, _data.EffectPoolSize, spawner);
            _gibs = new EffectPool(_gibsPrefab, _data.EffectPoolSize, spawner);
            var effects = new CrawlerEffects(_deathEffects, _gibs);
            var reach = target.GetComponent<IMeleeReach>();
            var context = new CrawlerContext(target, reach, effects, fireAcid);
            _crawlers = new ObjectPool<CrawlerController>(
                () => CreateCrawler(context, spawner),
                crawler => crawler.gameObject.SetActive(true),
                crawler => crawler.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                _rules.AliveCap,
                _rules.AliveCap
            );
            _rumbles = new BurrowRumbles(spawner, _rumblePrefab, _burrows);
            _director.WaveStarted += (wave, _) => PlanWave(wave);
            _director.SpawnTelegraphed += StartRumble;
            _director.SpawnRequested += SpawnCrawler;
            _director.BossRequested += StartBoss;
        }

        public void SpawnAt(Vector3 position) => SpawnTrackedAt(position);

        public CrawlerController SpawnTrackedAt(Vector3 position, StoryEnemyKind kind = StoryEnemyKind.Crawler)
        {
            var wave = _director.Wave;
            var hp = Mathf.RoundToInt(_rules.CrawlerHp(wave) * StoryEnemyRoles.Health(kind));
            var speed = _rules.CrawlerSpeed(wave) * StoryEnemyRoles.Speed(kind);
            var variation = CrawlerVariation.Roll(_random, _data.Feel);
            var crawler = _crawlers.Get();
            _live.Add(crawler);
            var index = (int)kind;
            crawler.SetStoryRole(
                kind,
                _chapterModels != null && index < _chapterModels.Length ? _chapterModels[index] : null,
                _spawner
            );
            crawler.Activate(position, hp, speed, variation);
            return crawler;
        }

        public void ReleaseAll()
        {
            for (var index = _live.Count - 1; index >= 0; index--)
            {
                _crawlers.Release(_live[index]);
            }

            _live.Clear();
        }

        private void Update()
        {
            _director.Tick(Time.deltaTime);
            TickBoss(Time.deltaTime);
            _deathEffects.Recycle();
            _gibs.Recycle();
        }

        private CrawlerController CreateCrawler(CrawlerContext context, ISpawner spawner)
        {
            var crawler = spawner.Spawn(_crawlerPrefab);
            crawler.Initialize(_data, context, _flow.CrawlerLayer, ReleaseCrawler);
            crawler.Died += position => RaiseCrawlerDied(crawler, position);
            crawler.DiedWithKind += (pos, kind, isHeavy) => CrawlerDiedWithKind?.Invoke(pos, kind, isHeavy);
            crawler.Damaged += info => CrawlerDamaged?.Invoke(info);
            crawler.Attacked += pos => CrawlerAttacked?.Invoke(pos);
            CrawlerCreated?.Invoke(crawler);
            return crawler;
        }

        private void ReleaseCrawler(CrawlerController crawler)
        {
            _live.Remove(crawler);
            _crawlers.Release(crawler);
        }

        private void RaiseCrawlerDied(CrawlerController crawler, Vector3 position)
        {
            _director.NotifyKilled();
            CrawlerDefeated?.Invoke(crawler);
            CrawlerDied?.Invoke(position);
        }

        private void StartRumble(int burrow)
        {
            _rumbles.Start(burrow);
            RumbleStarted?.Invoke(_burrows[burrow].Rumble.position);
        }

        private void SpawnCrawler(int burrow)
        {
            _rumbles.Stop(burrow);
            var kind = _waveCursor < _waveQueue.Count ? _waveQueue[_waveCursor++] : StoryEnemyKind.Crawler;
            SpawnTrackedAt(_burrows[burrow].Spawn.position, kind);
        }

        private void PlanWave(int wave)
        {
            _waveQueue.Clear();
            _waveCursor = 0;
            if (_chapterModels != null && _chapterModels.Length > 0)
            {
                WaveComposition.PlanWave(wave, _random, _waveQueue);
            }
        }

        private void StartBoss()
        {
            _bossTimer = _rules.TelegraphSeconds;
            StartRumble(BossBurrowIndex);
        }

        private void TickBoss(float deltaTime)
        {
            if (_bossTimer <= 0f)
            {
                return;
            }

            _bossTimer -= deltaTime;
            if (_bossTimer <= 0f)
            {
                _rumbles.Stop(BossBurrowIndex);
                BossEmerged?.Invoke(_burrows[BossBurrowIndex].Spawn.position);
            }
        }
    }
}

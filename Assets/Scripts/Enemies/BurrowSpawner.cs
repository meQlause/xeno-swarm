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

        private WaveDirector _director;
        private WaveRules _rules;
        private ObjectPool<CrawlerController> _crawlers;
        private EffectPool _deathEffects;
        private EffectPool _gibs;
        private ParticleSystem[] _rumbles;
        private int[] _pendingRumbles;
        private float _bossTimer;

        public event Action<DamageInfo> CrawlerDamaged;

        public event Action<Vector3> CrawlerDied;

        public event Action<Vector3, DamageKind, bool> CrawlerDiedWithKind;

        public event Action<Vector3> CrawlerAttacked;

        public event Action<CrawlerController> CrawlerCreated;

        public event Action<Vector3> BossEmerged;

        public event Action<Vector3> RumbleStarted;

        public int AliveCount => _live.Count;

        public void Bind(WaveDirector director, WaveRules rules, Transform target, ISpawner spawner)
        {
            _director = director;
            _rules = rules;
            _deathEffects = new EffectPool(_deathEffectPrefab, _data.EffectPoolSize, spawner);
            _gibs = new EffectPool(_gibsPrefab, _data.EffectPoolSize, spawner);
            var effects = new CrawlerEffects(_deathEffects, _gibs);
            var reach = target.GetComponent<IMeleeReach>();
            var context = new CrawlerContext(target, target.GetComponent<IDamageable>(), reach, effects);
            _crawlers = new ObjectPool<CrawlerController>(
                () => CreateCrawler(context, spawner),
                crawler => crawler.gameObject.SetActive(true),
                crawler => crawler.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                rules.AliveCap,
                rules.AliveCap
            );
            CreateRumbles(spawner);
            director.SpawnTelegraphed += StartRumble;
            director.SpawnRequested += SpawnCrawler;
            director.BossRequested += StartBoss;
        }

        public void SpawnAt(Vector3 position)
        {
            var wave = _director.Wave;
            var hp = Mathf.RoundToInt(_rules.CrawlerHp(wave));
            var variation = CrawlerVariation.Roll(_random, _data.Feel);
            var crawler = _crawlers.Get();
            _live.Add(crawler);
            crawler.Activate(position, hp, _rules.CrawlerSpeed(wave), variation);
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
            crawler.Died += RaiseCrawlerDied;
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

        private void RaiseCrawlerDied(Vector3 position)
        {
            _director.NotifyKilled();
            CrawlerDied?.Invoke(position);
        }

        private void CreateRumbles(ISpawner spawner)
        {
            _rumbles = new ParticleSystem[_burrows.Length];
            _pendingRumbles = new int[_burrows.Length];
            for (var index = 0; index < _burrows.Length; index++)
            {
                var anchor = _burrows[index].Rumble;
                _rumbles[index] = spawner.Spawn(_rumblePrefab);
                _rumbles[index].transform.SetPositionAndRotation(anchor.position, anchor.rotation);
                _rumbles[index].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void StartRumble(int burrow)
        {
            _pendingRumbles[burrow]++;
            _rumbles[burrow].Play(true);
            RumbleStarted?.Invoke(_burrows[burrow].Rumble.position);
        }

        private void StopRumble(int burrow)
        {
            _pendingRumbles[burrow]--;
            if (_pendingRumbles[burrow] == 0)
            {
                _rumbles[burrow].Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        private void SpawnCrawler(int burrow)
        {
            StopRumble(burrow);
            SpawnAt(_burrows[burrow].Spawn.position);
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
                StopRumble(BossBurrowIndex);
                BossEmerged?.Invoke(_burrows[BossBurrowIndex].Spawn.position);
            }
        }
    }
}

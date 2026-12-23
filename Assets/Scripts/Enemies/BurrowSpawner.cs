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
        private readonly WaveQueue _queue = new WaveQueue();
        private readonly BossTelegraph _bossTelegraph = new BossTelegraph();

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
        private BurrowRumbles _rumbles;
        private ISpawner _spawner;
        private int _nextId;

        public event Action<DamageInfo> CrawlerDamaged;
        public event Action<int, DamageInfo> CrawlerHit;
        public event Action<Vector3> CrawlerDied;
        public event Action<Vector3, DamageKind, bool> CrawlerDiedWithKind;
        public event Action<Vector3> CrawlerAttacked;
        public event Action<CrawlerController> CrawlerCreated;
        public event Action<CrawlerController> CrawlerDefeated;
        public event Action<Vector3> BossEmerged;
        public event Action<Vector3> RumbleStarted;

        public bool IsSimulating { get; set; } = true;
        public IReadOnlyList<CrawlerController> Live => _live;
        public CrawlerEffects Effects { get; private set; }
        public AlienWorld World { get; private set; }
        public WaveDirector Director => _director;
        public int SpawnCapacity => Mathf.Max(0, _rules.AliveCap - _live.Count);

        public void Bind(WaveContext waves, PlayerTargets targets, ISpawner spawner, Action<Vector3, Vector3> fireAcid)
        {
            _director = waves.Director;
            _rules = waves.Rules;
            _spawner = spawner;
            Effects = CrawlerEffects.Create(_deathEffectPrefab, _gibsPrefab, _data.EffectPoolSize, spawner);
            World = new AlienWorld(_data.Aliens, targets, _random, new AlienAssets(_rumblePrefab.gameObject, spawner));
            World.AmbushTold += position => RumbleStarted?.Invoke(position);
            _crawlers = new ObjectPool<CrawlerController>(
                () => CreateCrawler(new CrawlerContext(targets, Effects, World, fireAcid), spawner),
                crawler => crawler.gameObject.SetActive(true),
                crawler => crawler.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                _rules.AliveCap,
                _rules.AliveCap
            );
            _rumbles = new BurrowRumbles(spawner, _rumblePrefab, _burrows);
            _director.WaveStarted += (wave, _) =>
                _queue.Plan(wave, _random, _chapterModels != null && _chapterModels.Length > 0);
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
            var crawler = _crawlers.Get();
            _live.Add(crawler);
            _nextId = GhostFrame.NextId(_nextId);
            crawler.EnemyId = _nextId;
            crawler.SetStoryRole(kind, ModelFor(kind), _spawner);
            crawler.Activate(position, hp, speed, CrawlerVariation.Roll(_random, _data.Feel));
            return crawler;
        }

        public GameObject ModelFor(StoryEnemyKind kind) =>
            _chapterModels != null && (int)kind < _chapterModels.Length ? _chapterModels[(int)kind] : null;

        public void ReleaseAll()
        {
            for (var index = _live.Count - 1; index >= 0; index--)
            {
                _crawlers.Release(_live[index]);
            }

            _live.Clear();
            World.Clear();
        }

        public void ResetRun()
        {
            ReleaseAll();
            _rumbles.StopAll();
            _bossTelegraph.Cancel();
        }

        private void Update()
        {
            if (IsSimulating)
            {
                _director.Tick(Time.deltaTime);
                if (_bossTelegraph.Tick(Time.deltaTime))
                {
                    EmergeBoss();
                }
            }

            World.Tick(Time.deltaTime);
            Effects.Recycle();
        }

        private CrawlerController CreateCrawler(CrawlerContext context, ISpawner spawner)
        {
            var crawler = spawner.Spawn(_crawlerPrefab);
            crawler.Initialize(_data, context, _flow.CrawlerLayer, ReleaseCrawler);
            crawler.Died += position => RaiseCrawlerDied(crawler, position);
            crawler.DiedWithKind += (pos, kind, isHeavy) => CrawlerDiedWithKind?.Invoke(pos, kind, isHeavy);
            crawler.Damaged += info => RaiseCrawlerDamaged(crawler, info);
            crawler.Attacked += pos => CrawlerAttacked?.Invoke(pos);
            CrawlerCreated?.Invoke(crawler);
            return crawler;
        }

        private void RaiseCrawlerDamaged(CrawlerController crawler, DamageInfo info)
        {
            CrawlerDamaged?.Invoke(info);
            CrawlerHit?.Invoke(crawler.EnemyId, info);
        }

        private void ReleaseCrawler(CrawlerController crawler)
        {
            _live.Remove(crawler);
            _crawlers.Release(crawler);
        }

        private void RaiseCrawlerDied(CrawlerController crawler, Vector3 position)
        {
            World.LeaveRemains(crawler.Kind, position, true);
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
            SpawnTrackedAt(_burrows[burrow].Spawn.position, _queue.Next());
        }

        private void StartBoss()
        {
            _bossTelegraph.Start(_rules.TelegraphSeconds);
            StartRumble(BossBurrowIndex);
        }

        private void EmergeBoss()
        {
            _rumbles.Stop(BossBurrowIndex);
            BossEmerged?.Invoke(_burrows[BossBurrowIndex].Spawn.position);
        }
    }
}

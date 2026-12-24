using System;
using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Enemies
{
    public class GhostField : MonoBehaviour, ITargetSource
    {
        private readonly Dictionary<int, CrawlerGhost> _byId = new Dictionary<int, CrawlerGhost>();
        private readonly List<CrawlerGhost> _active = new List<CrawlerGhost>();

        [SerializeField]
        private GhostSettings _settings;

        [SerializeField]
        private EnemyData _data;

        [SerializeField]
        private CrawlerController _crawlerPrefab;

        [SerializeField]
        private FlowFieldService _flow;

        [SerializeField]
        private BurrowSpawner _burrows;

        [SerializeField]
        private BossSpawner _bosses;

        private ObjectPool<CrawlerGhost> _pool;
        private BossGhost _boss;
        private bool _isBound;

        public event Action<DamageInfo> HitShown;

        public int Wave { get; set; }

        public int Count => _isBound && _boss.TryGetPosition(out _) ? _active.Count + 1 : _active.Count;

        public Vector3 PositionAt(int index)
        {
            if (index < _active.Count)
            {
                return _active[index].Position;
            }

            _boss.TryGetPosition(out var position);
            return position;
        }

        public void Bind(ISpawner spawner)
        {
            _bosses.MirrorOnly();
            var crawlers = (spawner, _burrows.World, (Action<Vector3, Vector3>)_bosses.FireChapterAcid);
            var context = new GhostContext(_data, _settings, _flow.CrawlerLayer, crawlers);
            var crawlerContext = new CrawlerContext(new PlayerTargets(), _burrows.Effects, _burrows.World, null);
            _pool = new ObjectPool<CrawlerGhost>(
                () => CreateGhost(spawner, crawlerContext, context),
                ghost => ghost.Crawler.gameObject.SetActive(true),
                ghost => ghost.Crawler.gameObject.SetActive(false),
                ghost => PooledObjects.Destroy(ghost.Crawler),
                false,
                _settings.PoolSize,
                _settings.PoolSize
            );
            _boss = new BossGhost(_bosses, _settings);
            _isBound = true;
        }

        public void Apply(GhostFrame[] frames, int count)
        {
            var now = Time.unscaledTime;
            for (var index = 0; index < count; index++)
            {
                if (frames[index].Tag.Kind == GhostKind.Boss)
                {
                    _boss.Receive(frames[index], Wave, now);
                }
                else
                {
                    ApplyCrawler(frames[index], now);
                }
            }
        }

        public void ShowHit(HitReport report)
        {
            if (TryPlayHit(report, out var position))
            {
                var point = position + (Vector3.up * _settings.HitNumberHeight);
                HitShown?.Invoke(new DamageInfo(report.Amount, report.IsCrit, point, Vector3.zero));
            }
        }

        public void CollectInSight(List<Vector3> places)
        {
            foreach (var ghost in _active)
            {
                if (ghost.IsInSight)
                {
                    places.Add(ghost.Position);
                }
            }
        }

        public void ClearAll()
        {
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                Remove(index);
            }

            _boss?.Hide();
        }

        public void ShowBossCue(BossCue cue) => _boss?.Show(cue);

        public void MirrorBossHealth(int current) => _boss?.MirrorHealth(current);

        private void Update()
        {
            if (!_isBound)
            {
                return;
            }

            var now = Time.unscaledTime;
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                var ghost = _active[index];
                if (now - ghost.LastSeen > _settings.StaleSeconds)
                {
                    Remove(index);
                    continue;
                }

                ghost.Step(Time.deltaTime);
            }

            _boss.Step(Time.deltaTime, now);
        }

        private bool TryPlayHit(HitReport report, out Vector3 position)
        {
            position = default;
            if (report.TargetId == GhostFrame.BossId)
            {
                return _boss.TryGetPosition(out position);
            }

            if (!_byId.TryGetValue(report.TargetId, out var ghost))
            {
                return false;
            }

            ghost.PlayHit(report.IsCrit);
            position = ghost.Position;
            return true;
        }

        private CrawlerGhost CreateGhost(ISpawner spawner, CrawlerContext crawlerContext, GhostContext context)
        {
            var crawler = spawner.Spawn(_crawlerPrefab);
            crawler.Initialize(_data, crawlerContext, _flow.CrawlerLayer, null);
            return new CrawlerGhost(crawler, crawlerContext.Effects, context);
        }

        private void ApplyCrawler(GhostFrame frame, float now)
        {
            if (_byId.TryGetValue(frame.Key, out var ghost))
            {
                if (!ghost.IsRespawnedBy(frame))
                {
                    ghost.Receive(frame, now);
                    return;
                }

                Remove(_active.IndexOf(ghost));
            }

            ghost = _pool.Get();
            ghost.Show(frame, _burrows.ModelFor((StoryEnemyKind)frame.Tag.Variant), now);
            _byId[frame.Key] = ghost;
            _active.Add(ghost);
        }

        private void Remove(int index)
        {
            var ghost = _active[index];
            _byId.Remove(ghost.Key);
            _active.RemoveAt(index);
            _pool.Release(ghost);
        }
    }
}

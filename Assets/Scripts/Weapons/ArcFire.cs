using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class ArcFire : IHeavyFire
    {
        private const float FizzleShare = 0.5f;

        private readonly HeavyWeaponData _data;
        private readonly FireContext _context;
        private readonly BoltCaster _caster;
        private readonly Collider[] _hits;
        private readonly Vector3[] _positions;
        private readonly bool[] _visited;

        public ArcFire(HeavyWeaponData data, FireContext context)
        {
            _data = data;
            _context = context;
            _caster = new BoltCaster(data.Bolt);
            var capacity = Math.Max(4, data.Bolt.BlastCapacity);
            _hits = new Collider[capacity];
            _positions = new Vector3[capacity];
            _visited = new bool[capacity];
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            var direction = new Vector3(aim.x, 0f, aim.z).normalized;
            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                direction = Vector3.forward;
            }

            if (!_caster.TryCast(new BoltPath(origin, direction, _data.Bolt.Range), shooter, out var primary))
            {
                Discharge(origin, direction * (_data.Bolt.Range * FizzleShare));
                return;
            }

            Discharge(origin, primary.Travel);
            var isWet = primary.Collider.TryGetComponent<IStatusTarget>(out var status) && status.IsWet;
            if (primary.Collider.TryGetComponent<IDamageable>(out var firstTarget))
            {
                Strike(firstTarget, new ArcHit(primary.Point, direction, 0, isWet));
            }

            status?.ApplyElement(DamageKind.Shock, 1f);
            ChainFrom(primary.Point, primary.Collider, isWet);
        }

        private void Discharge(Vector3 origin, Vector3 travel)
        {
            _context.Effects.Arcs?.StartAt(origin);
            _context.Effects.Arcs?.Strike(origin + travel);
        }

        private void ChainFrom(Vector3 startPoint, Collider primaryCollider, bool isWet)
        {
            var range = _data.ChainRange * ElementCombos.ShockChainMultiplier(isWet);
            var count = GatherCandidates(startPoint, primaryCollider, range);
            if (count <= 0)
            {
                return;
            }

            var positionsSpan = new ReadOnlySpan<Vector3>(_positions, 0, count);
            var visitedSpan = new Span<bool>(_visited, 0, count);
            var cursor = startPoint;
            for (var hop = 1; hop <= _data.ChainTargets; hop++)
            {
                var next = ArcChainRules.NextTarget(cursor, positionsSpan, visitedSpan, range);
                if (next < 0)
                {
                    break;
                }

                cursor = StrikeHop(next, cursor, hop, isWet);
            }
        }

        private Vector3 StrikeHop(int next, Vector3 cursor, int hop, bool isWet)
        {
            var point = _positions[next];
            var leap = (point - cursor).normalized;
            _context.Effects.Arcs?.Leap(point);
            if (_hits[next].TryGetComponent<IDamageable>(out var victim))
            {
                Strike(victim, new ArcHit(point, leap, hop, isWet));
            }

            if (_hits[next].TryGetComponent<IStatusTarget>(out var nextStatus))
            {
                nextStatus.ApplyElement(DamageKind.Shock, 1f);
            }

            return point;
        }

        private int GatherCandidates(Vector3 center, Collider primaryCollider, float range)
        {
            var count = Physics.OverlapSphereNonAlloc(center, range * 2f, _hits, _data.Bolt.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                _positions[index] = _hits[index].transform.position;
                _visited[index] = _hits[index] == primaryCollider;
            }

            return count;
        }

        private void Strike(IDamageable victim, ArcHit hit)
        {
            var bolt = _data.Bolt;
            var stats = _context.Services.Stats;
            var scale = ArcChainRules.ChainDamageScale(hit.Hop) * ElementCombos.ShockChainMultiplier(hit.IsWet);
            var damage = Mathf.RoundToInt(bolt.Damage * scale);
            var hitStats = new HitStats(
                damage,
                stats.DamageBonus,
                bolt.CritChance + stats.CritChanceBonus,
                bolt.CritMultiplier + stats.CritMultiplierBonus
            );
            victim.ReceiveDamage(
                _context.Services.Rules.Roll(hitStats, hit.Point, hit.Direction).WithKind(DamageKind.Shock)
            );
            _context.Effects.Hit.Play(hit.Point, Quaternion.LookRotation(hit.Direction));
        }

        private readonly struct ArcHit
        {
            public ArcHit(Vector3 point, Vector3 direction, int hop, bool isWet)
            {
                Point = point;
                Direction = direction;
                Hop = hop;
                IsWet = isWet;
            }

            public Vector3 Point { get; }
            public Vector3 Direction { get; }
            public int Hop { get; }
            public bool IsWet { get; }
        }
    }
}

using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class ChainArcBurst
    {
        private readonly WeaponData _data;
        private readonly WeaponServices _services;
        private readonly ShotEffects _effects;
        private readonly Collider[] _hits;
        private readonly Vector3[] _positions;
        private readonly bool[] _visited;

        public ChainArcBurst(WeaponData data, WeaponServices services, ShotEffects effects)
        {
            _data = data;
            _services = services;
            _effects = effects;
            var capacity = Math.Max(4, data.BlastCapacity);
            _hits = new Collider[capacity];
            _positions = new Vector3[capacity];
            _visited = new bool[capacity];
        }

        public void Trigger(Vector3 startPoint, Collider primaryCollider, float damageBonus, bool isWet)
        {
            var range = SignatureRules.ChainArcRangeFor(true) * ElementCombos.ShockChainMultiplier(isWet);
            var count = GatherCandidates(startPoint, primaryCollider, range);
            if (count <= 0)
            {
                return;
            }

            var positionsSpan = new ReadOnlySpan<Vector3>(_positions, 0, count);
            var visitedSpan = new Span<bool>(_visited, 0, count);
            var cursor = startPoint;
            _effects.Arcs?.StartAt(startPoint);
            var hops = SignatureRules.ChainArcCountFor(true);
            for (var hop = 1; hop <= hops; hop++)
            {
                var next = ArcChainRules.NextTarget(cursor, positionsSpan, visitedSpan, range);
                if (next < 0)
                {
                    break;
                }

                StrikeNext(new ChainStep(next, cursor, damageBonus, hop), ElementCombos.ShockChainMultiplier(isWet));
                cursor = _positions[next];
            }
        }

        private int GatherCandidates(Vector3 center, Collider primaryCollider, float range)
        {
            var count = Physics.OverlapSphereNonAlloc(center, range, _hits, _data.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                _positions[index] = _hits[index].transform.position;
                _visited[index] = _hits[index] == primaryCollider;
            }

            return count;
        }

        private void StrikeNext(ChainStep step, float wetScale)
        {
            var target = _hits[step.Index];
            var point = _positions[step.Index];
            var direction = (point - step.From).normalized;
            if (target.TryGetComponent<IDamageable>(out var victim))
            {
                var scaled = Mathf.RoundToInt(_data.Damage * ArcChainRules.ChainDamageScale(step.Hop) * wetScale);
                var stats = new HitStats(scaled, step.DamageBonus, 0f, 1f);
                victim.ReceiveDamage(_services.Rules.Roll(stats, point, direction).WithKind(DamageKind.Shock));
            }

            if (target.TryGetComponent<IStatusTarget>(out var status))
            {
                status.ApplyElement(DamageKind.Shock, 1f);
            }

            _effects.Arcs?.Leap(point);
            _effects.Hit.Play(point, Quaternion.LookRotation(direction));
        }

        private readonly struct ChainStep
        {
            public ChainStep(int index, Vector3 from, float damageBonus, int hop)
            {
                Index = index;
                From = from;
                DamageBonus = damageBonus;
                Hop = hop;
            }

            public int Index { get; }
            public Vector3 From { get; }
            public float DamageBonus { get; }
            public int Hop { get; }
        }
    }
}

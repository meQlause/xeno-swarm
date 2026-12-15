using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class CrawlerCombat
    {
        private readonly EnemyData _data;
        private readonly CrawlerContext _context;
        private readonly CrawlerVisuals _visuals;
        private readonly CrawlerAttack _attack;
        private AttackPhase _lastPhase;
        private StoryEnemyKind _kind;

        internal CrawlerCombat(EnemyData data, CrawlerContext context, CrawlerVisuals visuals)
        {
            _data = data;
            _context = context;
            _visuals = visuals;
            _attack = new CrawlerAttack(data.WindUpSeconds, data.CooldownSeconds);
        }

        internal AttackPhase Phase => _attack.Phase;
        internal StoryEnemyKind Kind => _kind;

        internal void Reset(StoryEnemyKind kind)
        {
            _kind = kind;
            _lastPhase = AttackPhase.Chase;
            _attack.Reset();
        }

        internal bool InRange(bool stopped, Vector3 heading, Vector3 origin, PlayerTarget target)
        {
            if (stopped)
            {
                return false;
            }

            if (_kind == StoryEnemyKind.Spitter && _context.FireAcid != null)
            {
                var height = Vector3.up * 0.85f;
                return heading.sqrMagnitude <= 18f * 18f
                    && !Physics.Linecast(origin + height, target.Position + height, 1 << 9);
            }

            return !target.IsOutOfReach && heading.sqrMagnitude <= _data.AttackRange * _data.AttackRange;
        }

        internal bool Advance(float seconds, bool inRange)
        {
            var phase = _attack.Tick(seconds, inRange);
            if (phase == AttackPhase.WindUp && _lastPhase != AttackPhase.WindUp)
            {
                _visuals.PlayAttack();
            }

            _lastPhase = phase;
            return phase == AttackPhase.Strike;
        }

        internal void Strike(Vector3 origin, Vector3 heading, PlayerTarget target)
        {
            if (_kind == StoryEnemyKind.Spitter && _context.FireAcid != null)
            {
                _context.FireAcid.Invoke(origin + (Vector3.up * 0.85f), heading.normalized);
                return;
            }

            var damage = Mathf.Max(1, Mathf.RoundToInt(_data.Damage * StoryEnemyRoles.Damage(_kind)));
            target.Victim.ReceiveDamage(new DamageInfo(damage, false, target.Position, heading.normalized));
        }
    }
}

using ALS.Combat;
using UnityEngine;

namespace ALS.Weapons
{
    public class ConeFire : IHeavyFire
    {
        private readonly HeavyWeaponData _data;
        private readonly FireContext _context;
        private readonly FlameBurn _burn;
        private readonly Collider[] _hits;

        public ConeFire(HeavyWeaponData data, FireContext context, FlameBurn burn)
        {
            _data = data;
            _context = context;
            _burn = burn;
            _hits = new Collider[data.Bolt.BlastCapacity];
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            var cone = new Cone(origin, aim, _data.ConeRange, _data.ConeHalfAngle);
            var count = Physics.OverlapSphereNonAlloc(origin, _data.ConeRange, _hits, _data.Bolt.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                if (cone.Contains(_hits[index].transform.position))
                {
                    Scorch(_hits[index], aim);
                }
            }
        }

        private void Scorch(Collider target, Vector3 aim)
        {
            if (!target.TryGetComponent<IDamageable>(out var victim))
            {
                return;
            }

            var bolt = _data.Bolt;
            var stats = _context.Services.Stats;
            var crit = bolt.CritChance + stats.CritChanceBonus;
            var hitStats = new HitStats(bolt.Damage, stats.DamageBonus, crit, bolt.CritMultiplier);
            var point = target.transform.position;
            victim.ReceiveDamage(_context.Services.Rules.Roll(hitStats, point, aim));
            _burn.Ignite(target);
            _context.HitEffects.Play(point, Quaternion.LookRotation(aim));
        }
    }
}

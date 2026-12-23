using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class ConeFire : IHeavyFire, IHeavyTicker
    {
        private const float HoldShots = 1.8f;
        private const int MaxImpacts = 4;

        private readonly HeavyWeaponData _data;
        private readonly FireContext _context;
        private readonly FlameBurn _burn;
        private readonly Collider[] _hits;
        private readonly ShotStream _stream;
        private int _impactsLeft;

        public ConeFire(HeavyWeaponData data, FireContext context, FlameBurn burn)
        {
            _data = data;
            _context = context;
            _burn = burn;
            _hits = new Collider[data.Bolt.BlastCapacity];
            var look = data.Look;
            if (look != null && look.Stream != null)
            {
                _stream = new ShotStream(look.Stream, context.Spawner, HoldShots / data.FireRate);
            }
        }

        public void Tick(float deltaTime)
        {
            _stream?.Tick(deltaTime);
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _stream?.Hold(origin, aim, shooter);
            _impactsLeft = MaxImpacts;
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
            victim.ReceiveDamage(_context.Services.Rules.Roll(hitStats, point, aim).WithKind(DamageKind.Fire));
            if (target.TryGetComponent<IStatusTarget>(out var statusTarget))
            {
                statusTarget.ApplyElement(DamageKind.Fire, 1f);
            }

            ApplyStaggerAndPatch(target, point, aim, stats.HasSignature((int)_data.Signature.Mod));
            PlayImpact(point, aim);
        }

        private void PlayImpact(Vector3 point, Vector3 aim)
        {
            if (_impactsLeft <= 0)
            {
                return;
            }

            _impactsLeft--;
            _context.Effects.Hit.Play(point, Quaternion.LookRotation(aim));
        }

        private void ApplyStaggerAndPatch(Collider target, Vector3 point, Vector3 aim, bool hasSignature)
        {
            var bolt = _data.Bolt;
            if (bolt.AlwaysStagger && target.TryGetComponent<IStaggerable>(out var staggerable))
            {
                var push = aim.normalized * bolt.StaggerDistance;
                staggerable.Stagger(new StaggerImpulse(push, bolt.StaggerSlowScale, bolt.StaggerSeconds));
            }

            if (_data.BurnDamagePerTick > 0)
            {
                _burn.Ignite(target);
            }

            if (hasSignature)
            {
                _burn.AddPatch(point, bolt.EnemyMask);
            }
        }
    }
}

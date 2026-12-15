using ALS.Combat;
using UnityEngine;

namespace ALS.Weapons
{
    public class ShotSimulator
    {
        private readonly WeaponData _data;
        private readonly WeaponServices _services;
        private readonly BoltCaster _caster;
        private readonly BoltBlast _blast;
        private readonly BoltGround _ground;

        public ShotSimulator(WeaponData data, WeaponServices services)
        {
            _data = data;
            _services = services;
            _caster = new BoltCaster(data);
            _blast = new BoltBlast(data, services.Rules, services.OnBlast);
            _ground = new BoltGround(data.GroundMask, data.GroundProbeRise, data.GroundProbeRange);
        }

        public void Shoot(Vector3 origin, Vector3 aim, Transform shooter)
        {
            var aimed = SpreadRules.Apply(aim, _data.SpreadDegrees, _services.Random);
            var count = 1 + _services.Stats.ExtraBolts;
            for (var index = 0; index < count; index++)
            {
                Trace(origin, SpreadRules.Fan(aimed, index, count, _data.MultiBoltSpreadDegrees), shooter);
            }
        }

        private void Trace(Vector3 origin, Vector3 aim, Transform shooter)
        {
            var feet = shooter.position;
            var direction = BoltRules.FlightDirection(aim, FlightSlope(feet, aim));
            var height = Mathf.Max(feet.y, _ground.Height(origin, feet.y)) + _data.BoltHeight;
            var position = new Vector3(origin.x, height, origin.z);
            var travelled = 0f;
            var pierceLeft = _data.BasePierce + _services.Stats.Pierce;
            while (travelled < _data.Range)
            {
                var path = new BoltPath(position, direction, _data.Range - travelled);
                if (!_caster.TryCast(path, shooter, out var hit))
                {
                    return;
                }

                var isDamageable = Strike(hit, direction);
                if (!isDamageable || pierceLeft <= 0 || !CanPierce(hit.Collider))
                {
                    return;
                }

                pierceLeft--;
                position += hit.Travel;
                travelled += hit.Travel.magnitude;
            }
        }

        private bool Strike(BoltHit hit, Vector3 direction)
        {
            var stats = _services.Stats;
            var isDamageable = BoltBlast.TryDamageable(hit.Collider, out var target);
            if (isDamageable)
            {
                var hitStats = new HitStats(
                    _data.Damage,
                    stats.DamageBonus,
                    _data.CritChance + stats.CritChanceBonus,
                    _data.CritMultiplier + stats.CritMultiplierBonus
                );
                target.ReceiveDamage(_services.Rules.Roll(hitStats, hit.Point, direction));
            }

            if (stats.HasExplosion)
            {
                _blast.Detonate(hit.Point, stats.DamageBonus);
            }

            return isDamageable;
        }

        private float FlightSlope(Vector3 feet, Vector3 aim)
        {
            var ahead = feet + (new Vector3(aim.x, 0f, aim.z).normalized * _data.ProbeAhead);
            var rise = new Vector2(_ground.Height(feet, feet.y), _ground.Height(ahead, feet.y));
            return BoltRules.Slope(rise.x, rise.y, _data.ProbeAhead, _data.MaxSlope);
        }

        private bool CanPierce(Collider struck)
        {
            var isEnemy = (_data.EnemyMask.value & (1 << struck.gameObject.layer)) != 0;
            return BoltRules.CanPierce(isEnemy, _data.PiercesEnemiesOnly);
        }
    }
}

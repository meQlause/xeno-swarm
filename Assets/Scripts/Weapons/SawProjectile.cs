using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Weapons
{
    public class SawProjectile : MonoBehaviour
    {
        private const float BounceClearance = 0.25f;
        private const float SpinDegreesPerSecond = 720f;
        private static readonly Vector3 _visualScale = new Vector3(0.45f, 0.05f, 0.45f);
        private static readonly Color _visualColor = new Color(0.95f, 0.55f, 0.15f, 1f);

        private HeavyWeaponData _data;
        private FireContext _context;
        private BoltCaster _caster;
        private Action<SawProjectile> _release;
        private Transform _shooter;
        private Transform _visual;
        private Vector3 _direction;
        private float _travelled;
        private int _bouncesLeft;

        public void Initialize(HeavyWeaponData data, FireContext context, Action<SawProjectile> release)
        {
            _data = data;
            _context = context;
            _caster = new BoltCaster(data.Bolt);
            _release = release;
            if (_visual == null && !ShotBody.TryAttach(data.Look, context.Spawner, transform, out _visual))
            {
                _visual = WeaponFallbackVisual.Create(transform, PrimitiveType.Cylinder, _visualScale, _visualColor);
            }
        }

        public void Launch(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _shooter = shooter;
            _travelled = 0f;
            _bouncesLeft = _data.RicochetBounces;
            var flat = new Vector3(aim.x, 0f, aim.z);
            _direction = flat.sqrMagnitude > Mathf.Epsilon ? flat.normalized : Vector3.forward;
            transform.SetPositionAndRotation(origin, Quaternion.LookRotation(_direction));
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (_visual != null)
            {
                _visual.Rotate(Vector3.up, SpinDegreesPerSecond * deltaTime, Space.Self);
            }

            var bolt = _data.Bolt;
            var distance = Mathf.Min(bolt.BoltSpeed * deltaTime, bolt.Range - _travelled);
            if (_caster.TryCast(new BoltPath(transform.position, _direction, distance), _shooter, out var hit))
            {
                StrikeAndBounce(hit);
                return;
            }

            transform.position += _direction * distance;
            _travelled += distance;
            if (_travelled >= bolt.Range)
            {
                _release(this);
            }
        }

        private void StrikeAndBounce(BoltHit hit)
        {
            if (hit.Collider.TryGetComponent<IDamageable>(out var victim))
            {
                var bolt = _data.Bolt;
                var stats = _context.Services.Stats;
                var hitStats = new HitStats(
                    bolt.Damage,
                    stats.DamageBonus,
                    bolt.CritChance + stats.CritChanceBonus,
                    bolt.CritMultiplier + stats.CritMultiplierBonus
                );
                victim.ReceiveDamage(_context.Services.Rules.Roll(hitStats, hit.Point, _direction));
            }

            _context.Effects.Hit.Play(hit.Point, Quaternion.LookRotation(hit.Normal));
            if (!RicochetRules.CanBounce(_bouncesLeft))
            {
                _release(this);
                return;
            }

            _bouncesLeft--;
            _direction = RicochetRules.ReflectFlat(_direction, hit.Normal);
            transform.SetPositionAndRotation(
                hit.Point + (_direction * BounceClearance),
                Quaternion.LookRotation(_direction)
            );
        }
    }
}

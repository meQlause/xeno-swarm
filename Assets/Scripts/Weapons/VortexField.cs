using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class VortexField : MonoBehaviour
    {
        private const float SpinDegreesPerSecond = 360f;
        private const float LureRefreshSeconds = 0.25f;
        private const float PullScale = 2.2f;
        private static readonly Vector3 _visualScale = new Vector3(0.75f, 0.75f, 0.75f);
        private static readonly Color _visualColor = new Color(0.45f, 0.15f, 0.85f, 1f);

        private HeavyWeaponData _data;
        private FireContext _context;
        private BoltBlast _blast;
        private BoltCaster _caster;
        private Collider[] _hits;
        private Action<VortexField> _release;
        private Transform _shooter;
        private Transform _visual;
        private Vector3 _restScale;
        private Vector3 _velocity;
        private float _age;
        private float _damageBonus;
        private float _floorHeight;
        private bool _isPulling;

        public void Initialize(HeavyWeaponData data, FireContext context, Action<VortexField> release)
        {
            _data = data;
            _context = context;
            _blast = new BoltBlast(data.Bolt, context.Services.Rules);
            _caster = new BoltCaster(data.Bolt);
            _hits = new Collider[Math.Max(4, data.Bolt.BlastCapacity)];
            _release = release;
            if (_visual == null && !ShotBody.TryAttach(data.Look, context.Spawner, transform, out _visual))
            {
                _visual = WeaponFallbackVisual.Create(transform, PrimitiveType.Sphere, _visualScale, _visualColor);
            }

            _restScale = _visual.localScale;
        }

        public void Launch(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _shooter = shooter;
            _age = 0f;
            _isPulling = false;
            _floorHeight = shooter != null ? shooter.position.y + 0.3f : origin.y;
            _damageBonus = _context.Services.Stats.DamageBonus;
            _velocity = LobRules.LaunchVelocity(aim, _data.LobRange, _data.LobSeconds, _data.LobGravity);
            transform.position = origin;
            _visual.localScale = _restScale;
        }

        public bool Tick(float deltaTime)
        {
            if (_visual != null)
            {
                _visual.Rotate(Vector3.up, SpinDegreesPerSecond * deltaTime, Space.Self);
            }

            if (!_isPulling)
            {
                AdvanceFlight(deltaTime);
                return false;
            }

            _age += deltaTime;
            PullEnemies(deltaTime);
            if (_age >= _data.VortexDuration)
            {
                Implode();
                return true;
            }

            return false;
        }

        private void AdvanceFlight(float deltaTime)
        {
            _age += deltaTime;
            _velocity.y -= _data.LobGravity * deltaTime;
            var step = _velocity * deltaTime;
            var distance = step.magnitude;
            if (
                distance > Mathf.Epsilon
                && _caster.TryCast(new BoltPath(transform.position, step / distance, distance), _shooter, out var hit)
            )
            {
                ActivateAt(hit.Point);
                return;
            }

            transform.position += step;
            if (_age >= _data.LobSeconds * 1.5f || transform.position.y <= _floorHeight)
            {
                ActivateAt(transform.position);
            }
        }

        private void ActivateAt(Vector3 point)
        {
            _isPulling = true;
            _age = 0f;
            transform.position = new Vector3(point.x, Mathf.Max(point.y, _floorHeight), point.z);
            _visual.localScale = _restScale * PullScale;
        }

        private void PullEnemies(float deltaTime)
        {
            var radius = _data.VortexRadius;
            var count = Physics.OverlapSphereNonAlloc(transform.position, radius, _hits, _data.Bolt.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                var enemy = _hits[index].transform;
                var distance = Vector3.Distance(enemy.position, transform.position);
                var speed = _data.VortexPullSpeed * (0.5f + VortexRules.FalloffWeight(distance, radius));
                enemy.position += VortexRules.PullStep(enemy.position, transform.position, speed, deltaTime);
                if (_hits[index].TryGetComponent<ILurable>(out var lurable))
                {
                    lurable.Lure(transform.position, LureRefreshSeconds);
                }
            }
        }

        private void Implode()
        {
            _blast.Detonate(transform.position, _damageBonus);
            _context.Effects.Blast.Play(transform.position, Quaternion.identity);
            _release(this);
        }
    }
}

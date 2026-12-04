using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class PlasmaBolt : MonoBehaviour
    {
        [SerializeField]
        private TrailRenderer _trail;

        [SerializeField]
        private Transform _visual;

        private WeaponData _data;
        private WeaponServices _services;
        private BoltBlast _blast;
        private EffectPool _hitEffects;
        private Action<PlasmaBolt> _release;
        private Vector3 _direction;
        private float _travelled;
        private int _pierceLeft;

        public void Initialize(
            WeaponData data,
            WeaponServices services,
            EffectPool hitEffects,
            Action<PlasmaBolt> release
        )
        {
            _data = data;
            _services = services;
            _blast = new BoltBlast(data, services.Rules);
            _hitEffects = hitEffects;
            _release = release;
        }

        public void Launch(Vector3 origin, Vector3 direction)
        {
            _direction = direction;
            _travelled = 0f;
            _pierceLeft = _services.Stats.Pierce;
            var gameplayOrigin = new Vector3(origin.x, _data.BoltHeight, origin.z);
            transform.SetPositionAndRotation(gameplayOrigin, Quaternion.LookRotation(direction));
            _visual.localPosition = new Vector3(0f, origin.y - _data.BoltHeight, 0f);
            _trail.Clear();
            _trail.emitting = true;
        }

        private void Update()
        {
            var distance = Mathf.Min(_data.BoltSpeed * Time.deltaTime, _data.Range - _travelled);
            var origin = transform.position;
            if (
                Physics.SphereCast(
                    origin,
                    _data.BoltRadius,
                    _direction,
                    out var hit,
                    distance,
                    _data.HitMask,
                    QueryTriggerInteraction.Ignore
                )
            )
            {
                Strike(hit);
                return;
            }

            transform.position = origin + (_direction * distance);
            _travelled += distance;
            if (_travelled >= _data.Range)
            {
                Release();
            }
        }

        private void Release()
        {
            _trail.emitting = false;
            _trail.Clear();
            _release(this);
        }

        private void Strike(RaycastHit hit)
        {
            var stats = _services.Stats;
            var point = ImpactPoint(hit);
            var isDamageable = hit.collider.TryGetComponent<IDamageable>(out var target);
            if (isDamageable)
            {
                var hitStats = new HitStats(
                    _data.Damage,
                    stats.DamageBonus,
                    _data.CritChance + stats.CritChanceBonus,
                    _data.CritMultiplier
                );
                target.ReceiveDamage(_services.Rules.Roll(hitStats, point, _direction));
            }

            _hitEffects.Play(point, Quaternion.LookRotation(hit.normal));
            if (stats.HasExplosion)
            {
                _blast.Detonate(hit.point, stats.DamageBonus);
            }

            if (isDamageable && _pierceLeft > 0)
            {
                _pierceLeft--;
                transform.position += _direction * hit.distance;
                _travelled += hit.distance;
                return;
            }

            Release();
        }

        private Vector3 ImpactPoint(RaycastHit hit)
        {
            var tip = _visual.position + (_direction * hit.distance);
            return BoltImpact.Resolve(hit.collider, _services.Camera.position, tip, hit.point);
        }
    }
}

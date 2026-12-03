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

        private WeaponData _data;
        private DamageRules _rules;
        private EffectPool _hitEffects;
        private Action<PlasmaBolt> _release;
        private Vector3 _direction;
        private float _travelled;

        public void Initialize(WeaponData data, DamageRules rules, EffectPool hitEffects, Action<PlasmaBolt> release)
        {
            _data = data;
            _rules = rules;
            _hitEffects = hitEffects;
            _release = release;
        }

        public void Launch(Vector3 origin, Vector3 direction)
        {
            _direction = direction;
            _travelled = 0f;
            transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));
            _trail.Clear();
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
                _release(this);
            }
        }

        private void Strike(RaycastHit hit)
        {
            if (hit.collider.TryGetComponent<IDamageable>(out var target))
            {
                var stats = new HitStats(_data.Damage, 0f, _data.CritChance, _data.CritMultiplier);
                target.ReceiveDamage(_rules.Roll(stats, hit.point, _direction));
            }

            _hitEffects.Play(hit.point, Quaternion.LookRotation(hit.normal));
            _release(this);
        }
    }
}

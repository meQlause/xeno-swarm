using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public abstract class ShootableHazard : MonoBehaviour
    {
        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private Collider _body;

        [SerializeField]
        private Transform _center;

        [SerializeField]
        private GameObject _model;

        private Vector3 _lastHit = Vector3.forward;

        public event Action<Vector3> Triggered;

        protected HazardData Data => _data;

        protected HazardContext Context { get; private set; }

        protected HazardBlast Blast { get; private set; }

        protected Vector3 LastHitDirection => _lastHit;

        public void Bind(HazardContext context)
        {
            Context = context;
            Blast = new HazardBlast(_data);
            _health.ResetHealth(_data.Health);
            _health.Health.Damaged += OnDamaged;
            _health.Health.Died += OnDied;
        }

        protected abstract void Trigger(Vector3 center);

        private void OnDamaged(DamageInfo info)
        {
            if (info.Direction.sqrMagnitude > 0f)
            {
                _lastHit = info.Direction;
            }
        }

        private void OnDied()
        {
            _model.SetActive(false);
            _body.enabled = false;
            var center = _center.position;
            Context.Effects.Play(center, Quaternion.identity);
            Trigger(center);
            Triggered?.Invoke(center);
        }
    }
}

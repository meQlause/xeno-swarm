using System;
using UnityEngine;

namespace ALS.Weapons
{
    public class PlasmaGrenade : MonoBehaviour
    {
        [SerializeField]
        private TrailRenderer _trail;

        private HeavyWeaponData _data;
        private FireContext _context;
        private BoltBlast _blast;
        private BoltCaster _caster;
        private Action<PlasmaGrenade> _release;
        private Transform _shooter;
        private Vector3 _velocity;
        private float _age;
        private float _damageBonus;

        public void Initialize(HeavyWeaponData data, FireContext context, Action<PlasmaGrenade> release)
        {
            _data = data;
            _context = context;
            _blast = new BoltBlast(data.Bolt, context.Services.Rules);
            _caster = new BoltCaster(data.Bolt);
            _release = release;
        }

        public void Launch(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _shooter = shooter;
            _age = 0f;
            _damageBonus = _context.Services.Stats.DamageBonus;
            _velocity = LobRules.LaunchVelocity(aim, _data.LobRange, _data.LobSeconds, _data.LobGravity);
            transform.position = origin;
            _trail.Clear();
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            _age += deltaTime;
            _velocity.y -= _data.LobGravity * deltaTime;
            var step = _velocity * deltaTime;
            var path = new BoltPath(transform.position, step.normalized, step.magnitude);
            if (_caster.TryCast(path, _shooter, out var hit))
            {
                Detonate(hit.Point);
                return;
            }

            transform.position += step;
            if (_age >= _data.LobSeconds * 2f)
            {
                Detonate(transform.position);
            }
        }

        private void Detonate(Vector3 point)
        {
            _blast.Detonate(point, _damageBonus);
            _context.BlastEffects.Play(point, Quaternion.identity);
            _trail.Clear();
            _release(this);
        }
    }
}

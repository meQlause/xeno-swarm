using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    public class AcidGlob : MonoBehaviour
    {
        [SerializeField]
        private StampEffect _splash;

        [SerializeField]
        private StrikeSound _splashSound;

        private BossSpitData _data;
        private BossContext _context;
        private Action<AcidGlob> _release;
        private Vector3 _direction;
        private float _travelled;

        public void Initialize(BossSpitData data, BossContext context, Action<AcidGlob> release)
        {
            _data = data;
            _context = context;
            _release = release;
        }

        public void Launch(Vector3 origin, Vector3 direction)
        {
            _direction = direction;
            _travelled = 0f;
            transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));
        }

        private void Update()
        {
            var step = _data.Speed * Time.deltaTime;
            var start = transform.position;
            var position = start + (_direction * step);
            if (Physics.Linecast(start, position, out var wall, _data.ObstacleMask, QueryTriggerInteraction.Ignore))
            {
                Splash(wall.point);
                return;
            }

            transform.position = position;
            _travelled += step;
            if (_context.TryFindVictim(position, _data.HitRadius, out var victim))
            {
                Strike(position, victim);
            }
            else if (_travelled >= _data.Range)
            {
                _release(this);
            }
        }

        private void Strike(Vector3 position, IDamageable victim)
        {
            if (!_context.IsMirror)
            {
                victim.ReceiveDamage(new DamageInfo(_data.Damage, false, position, _direction));
            }

            Splash(position);
        }

        private void Splash(Vector3 position)
        {
            _context.Stage.Burst(_splash, position, transform.rotation);
            _context.Stage.Sound(_splashSound, position);
            _release(this);
        }
    }
}

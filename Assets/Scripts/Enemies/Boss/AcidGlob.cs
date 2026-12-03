using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    public class AcidGlob : MonoBehaviour
    {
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
            var position = transform.position + (_direction * step);
            transform.position = position;
            _travelled += step;
            var offset = _context.Target.position - position;
            offset.y = 0f;
            if (offset.sqrMagnitude <= _data.HitRadius * _data.HitRadius)
            {
                Strike(position);
            }
            else if (_travelled >= _data.Range)
            {
                _release(this);
            }
        }

        private void Strike(Vector3 position)
        {
            _context.Victim.ReceiveDamage(new DamageInfo(_data.Damage, false, position, _direction));
            _context.Effects.AcidHit.Play(position, Quaternion.identity);
            _release(this);
        }
    }
}

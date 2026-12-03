using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public class Crystal : MonoBehaviour
    {
        [SerializeField]
        private PropData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private Transform _center;

        private EffectPool _shatterEffects;

        public event Action<Vector3, int> Shattered;

        public void Bind(EffectPool shatterEffects)
        {
            _shatterEffects = shatterEffects;
            _health.ResetHealth(_data.Health);
            _health.Health.Died += OnDied;
        }

        private void OnDied()
        {
            var position = _center.position;
            _shatterEffects.Play(position, Quaternion.identity);
            gameObject.SetActive(false);
            Shattered?.Invoke(position, _data.OrbCount);
        }
    }
}

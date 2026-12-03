using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public class Barricade : MonoBehaviour
    {
        [SerializeField]
        private PropData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private Transform _center;

        [SerializeField]
        private GameObject _intactModel;

        [SerializeField]
        private GameObject _damagedModel;

        private EffectPool _breakEffects;

        public void Bind(EffectPool breakEffects)
        {
            _breakEffects = breakEffects;
            _health.ResetHealth(_data.Health);
            _health.Health.Changed += OnChanged;
            _health.Health.Died += OnDied;
        }

        private void OnChanged(int current, int max)
        {
            var isDamaged = PropRules.IsDamaged(current, max, _data.DamagedFraction);
            _intactModel.SetActive(!isDamaged);
            _damagedModel.SetActive(isDamaged);
        }

        private void OnDied()
        {
            _breakEffects.Play(_center.position, Quaternion.identity);
            gameObject.SetActive(false);
        }
    }
}

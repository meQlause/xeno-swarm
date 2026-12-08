using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class Generator : MonoBehaviour
    {
        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private GameObject _indicator;

        private PowerSwitch _switch;

        public event Action Powered;

        private void Start()
        {
            _switch = new PowerSwitch(_data.HitsRequired);
            new ShotSensor(_health, _data.Health).Shot += OnShot;
            _indicator.SetActive(false);
        }

        private void OnShot()
        {
            if (_switch.Hit())
            {
                _indicator.SetActive(true);
                Powered?.Invoke();
            }
        }
    }
}

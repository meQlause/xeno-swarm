using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class Turret : MonoBehaviour
    {
        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private GameObject _indicator;

        private DeviceContext _context;
        private HazardBlast _blast;
        private TurretClock _clock;

        public void Bind(DeviceContext context)
        {
            _context = context;
            _blast = new HazardBlast(_data);
            _clock = new TurretClock(_data.Seconds, _data.TickSeconds);
            new ShotSensor(_health, _data.Health).Shot += OnShot;
            _indicator.SetActive(false);
            enabled = false;
        }

        private void OnShot()
        {
            if (_clock.IsOnline || !_context.SpendScrap(_data.ScrapCost))
            {
                return;
            }

            _clock.Start();
            _indicator.SetActive(true);
            enabled = true;
        }

        private void Update()
        {
            for (var shots = _clock.Tick(Time.deltaTime); shots > 0; shots--)
            {
                _blast.DamageNearest(transform.position, _data.Damage);
            }

            if (!_clock.IsOnline)
            {
                _indicator.SetActive(false);
                enabled = false;
            }
        }
    }
}

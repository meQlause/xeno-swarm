using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class AlarmPanel : MonoBehaviour
    {
        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private GameObject _indicator;

        private HazardBlast _blast;
        private ZoneTimer _timer;

        private void Start()
        {
            _blast = new HazardBlast(_data);
            new ShotSensor(_health, _data.Health).Shot += Sound;
            _indicator.SetActive(false);
            enabled = false;
        }

        private void Sound()
        {
            if (enabled)
            {
                return;
            }

            _timer = new ZoneTimer(_data.Seconds);
            _blast.Lure(transform.position, _data.Seconds);
            _indicator.SetActive(true);
            enabled = true;
        }

        private void Update()
        {
            _timer.Tick(Time.deltaTime);
            if (!_timer.IsActive)
            {
                _indicator.SetActive(false);
                enabled = false;
            }
        }
    }
}

using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class Floodlight : MonoBehaviour
    {
        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private GameObject _beam;

        private HazardBlast _blast;
        private DamageTicker _ticker;

        private void Start()
        {
            _blast = new HazardBlast(_data);
            _ticker = new DamageTicker(_data.TickSeconds);
            new ShotSensor(_health, _data.Health).Shot += Toggle;
            _beam.SetActive(false);
            enabled = false;
        }

        private void Toggle()
        {
            enabled = !enabled;
            _beam.SetActive(enabled);
        }

        private void Update()
        {
            for (var ticks = _ticker.Advance(Time.deltaTime); ticks > 0; ticks--)
            {
                _blast.SlowCone(transform.position, transform.forward, _data.SlowScale, _data.TickSeconds * 2f);
            }
        }
    }
}

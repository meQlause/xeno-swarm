using UnityEngine;

namespace ALS.Map
{
    public class ZoneHazard : MonoBehaviour
    {
        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private bool _startsActive;

        private HazardBlast _blast;
        private ZoneTimer _timer;
        private DamageTicker _ticker;

        public void Begin()
        {
            _blast ??= new HazardBlast(_data);
            _timer = new ZoneTimer(_data.Seconds);
            _ticker = new DamageTicker(_data.TickSeconds);
            gameObject.SetActive(true);
        }

        private void Start()
        {
            if (_startsActive)
            {
                Begin();
            }
        }

        private void Update()
        {
            if (_timer == null)
            {
                return;
            }

            _timer.Tick(Time.deltaTime);
            if (!_timer.IsActive)
            {
                gameObject.SetActive(false);
                return;
            }

            for (var tick = _ticker.Advance(Time.deltaTime); tick > 0; tick--)
            {
                Apply();
            }
        }

        private void Apply()
        {
            var center = transform.position;
            if (_data.SlowScale < 1f)
            {
                _blast.Slow(center, _data.SlowScale, _data.TickSeconds * 2f);
            }

            if (_data.Damage > 0)
            {
                _blast.Damage(center, HazardRules.TickDamage(_data.Damage, _data.TickSeconds));
            }
        }
    }
}

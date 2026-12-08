using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class FragileSpan : MonoBehaviour
    {
        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private Collider _walkable;

        [SerializeField]
        private GameObject _intact;

        [SerializeField]
        private GameObject _fallen;

        private HazardContext _context;
        private ZoneTimer _fallTimer;

        public void Bind(HazardContext context)
        {
            _context = context;
            _health.ResetHealth(_data.Health);
            _health.Health.Died += OnBroken;
            enabled = false;
        }

        private void OnBroken()
        {
            _fallTimer = new ZoneTimer(_data.Seconds);
            enabled = true;
        }

        private void Update()
        {
            _fallTimer.Tick(Time.deltaTime);
            if (_fallTimer.IsActive)
            {
                return;
            }

            _walkable.enabled = false;
            _intact.SetActive(false);
            _fallen.SetActive(true);
            _context.Effects.Play(_walkable.bounds.center, Quaternion.identity);
            enabled = false;
        }
    }
}

using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class BarrelLeak : MonoBehaviour
    {
        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private ParticleSystem _sparks;

        private void Start()
        {
            _health.Health.Damaged += OnDamaged;
        }

        private void OnDamaged(DamageInfo info)
        {
            if (!_health.Health.IsDead && !_sparks.isPlaying)
            {
                _sparks.Play();
            }
        }
    }
}

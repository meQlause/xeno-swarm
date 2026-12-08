using System;
using ALS.Combat;

namespace ALS.Map
{
    public class ShotSensor
    {
        private readonly Health _health;
        private readonly int _maxHealth;

        public ShotSensor(HealthComponent source, int maxHealth)
        {
            _health = source.Health;
            _maxHealth = maxHealth;
            _health.Reset(maxHealth);
            _health.Damaged += _ => OnDamaged();
        }

        public event Action Shot;

        private void OnDamaged()
        {
            _health.Reset(_maxHealth);
            Shot?.Invoke();
        }
    }
}

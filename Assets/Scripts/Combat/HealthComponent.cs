using UnityEngine;

namespace ALS.Combat
{
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private int _maxHealth = 20;

        public Health Health { get; private set; }

        public void ReceiveDamage(DamageInfo info)
        {
            Health.Damage(info);
        }

        private void Awake()
        {
            Health = new Health(_maxHealth);
        }
    }
}

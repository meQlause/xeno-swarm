using System;
using UnityEngine;

namespace ALS.Combat
{
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private int _maxHealth = 20;

        [SerializeField]
        private float _invulnerableSeconds;

        private InvulnerabilityWindow _window;

        public event Action Evaded;

        public Health Health { get; private set; }

        public bool IsProtectedFromPlayers { get; set; }

        public void ReceiveDamage(DamageInfo info)
        {
            if (FriendlyFire.Blocks(info.Team, IsProtectedFromPlayers))
            {
                return;
            }

            if (_window.TryHit(Time.time))
            {
                Health.Damage(info);
                return;
            }

            Evaded?.Invoke();
        }

        public void GrantInvulnerability(float seconds)
        {
            _window.Extend(Time.time, seconds);
        }

        public void ResetHealth(int maxHealth)
        {
            Health.Reset(maxHealth);
        }

        private void Awake()
        {
            Health = new Health(_maxHealth);
            _window = new InvulnerabilityWindow(_invulnerableSeconds);
        }
    }
}

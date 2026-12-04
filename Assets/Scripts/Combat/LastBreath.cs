using System;
using ALS.Core;

namespace ALS.Combat
{
    public class LastBreath : IDeathSave
    {
        private readonly StatModifiers _stats;
        private readonly float _healthFraction;
        private bool _isReady = true;

        public LastBreath(StatModifiers stats, float healthFraction)
        {
            _stats = stats;
            _healthFraction = healthFraction;
        }

        public void Rearm()
        {
            _isReady = true;
        }

        public bool TryRescue(int maxHealth, out int health)
        {
            health = Math.Max(1, (int)Math.Round(maxHealth * _healthFraction));
            if (!_isReady || !_stats.IsActive(UpgradeEffect.LastBreath))
            {
                return false;
            }

            _isReady = false;
            return true;
        }
    }
}

using ALS.Combat;
using ALS.Core;
using ALS.Progression;

namespace ALS.Game
{
    public class UpgradeEffects
    {
        private readonly StatModifiers _stats;
        private readonly Health _health;

        public UpgradeEffects(StatModifiers stats, Health health)
        {
            _stats = stats;
            _health = health;
        }

        public void Apply(UpgradeData upgrade)
        {
            _stats.Apply(upgrade.Effect, upgrade.Amount);
            if (upgrade.Effect == UpgradeEffect.MaxHealth)
            {
                _health.SetMax(_health.Max + (int)upgrade.Amount, true);
            }
        }
    }
}

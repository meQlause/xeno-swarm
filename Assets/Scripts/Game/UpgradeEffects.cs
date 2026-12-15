using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Progression;

namespace ALS.Game
{
    public class UpgradeEffects
    {
        private readonly StatModifiers _stats;
        private readonly IReadOnlyList<Health> _healths;

        public UpgradeEffects(StatModifiers stats, IReadOnlyList<Health> healths)
        {
            _stats = stats;
            _healths = healths;
        }

        public void Apply(UpgradeData upgrade)
        {
            _stats.Apply(upgrade.Effect, upgrade.Amount);
            if (upgrade.Effect != UpgradeEffect.MaxHealth)
            {
                return;
            }

            for (var index = 0; index < _healths.Count; index++)
            {
                _healths[index].SetMax(_healths[index].Max + (int)upgrade.Amount, true);
            }
        }
    }
}

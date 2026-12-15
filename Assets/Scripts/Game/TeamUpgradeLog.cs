using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Progression;

namespace ALS.Game
{
    public class TeamUpgradeLog
    {
        private readonly List<int> _taken = new List<int>();
        private readonly List<Health> _healths = new List<Health>();
        private readonly UpgradeData[] _upgrades;

        public TeamUpgradeLog(UpgradeData[] upgrades)
        {
            _upgrades = upgrades;
        }

        public IReadOnlyList<Health> Healths => _healths;

        public IReadOnlyList<int> Taken => _taken;

        public void Record(int upgradeIndex) => _taken.Add(upgradeIndex);

        public void Clear()
        {
            foreach (var health in _healths)
            {
                Revert(health);
            }

            _taken.Clear();
        }

        public void Enroll(Health health)
        {
            Replay(health);
            _healths.Add(health);
        }

        public void Withdraw(Health health) => _healths.Remove(health);

        public void Replay(Health health)
        {
            foreach (var index in _taken)
            {
                var upgrade = _upgrades[index];
                if (upgrade.Effect == UpgradeEffect.MaxHealth)
                {
                    health.SetMax(health.Max + (int)upgrade.Amount, true);
                }
            }
        }

        private void Revert(Health health)
        {
            foreach (var index in _taken)
            {
                var upgrade = _upgrades[index];
                if (upgrade.Effect == UpgradeEffect.MaxHealth)
                {
                    health.SetMax(health.Max - (int)upgrade.Amount, false);
                }
            }
        }
    }
}

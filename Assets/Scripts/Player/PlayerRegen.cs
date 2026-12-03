using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class PlayerRegen : MonoBehaviour
    {
        private readonly RegenAccumulator _accumulator = new RegenAccumulator();

        [SerializeField]
        private HealthComponent _healthComponent;

        private StatModifiers _stats;

        public void Bind(StatModifiers stats)
        {
            _stats = stats;
        }

        private void Update()
        {
            var healed = _accumulator.Step(Time.deltaTime, _stats.RegenPerSecond);
            if (healed > 0)
            {
                _healthComponent.Health.Heal(healed);
            }
        }
    }
}

using ALS.Core;

namespace ALS.Game
{
    public class StanceCalculator
    {
        private readonly StatModifiers _stats;
        private readonly SkillTuning _tuning;

        public StanceCalculator(StatModifiers stats, SkillTuning tuning)
        {
            _stats = stats;
            _tuning = tuning;
        }

        public void Apply(StanceState state)
        {
            _stats.Stance.Clear();
            Brace(state);
            Siege(state);
            RunAndGun(state);
            BulletDancer(state);
        }

        private void Brace(StanceState state)
        {
            if (_stats.IsActive(UpgradeEffect.Brace) && state.IsStill)
            {
                _stats.Stance.DamageMultiplier *= 1f + _tuning.BraceDamageBonus;
                _stats.Stance.IsKnockbackImmune = true;
            }
        }

        private void Siege(StanceState state)
        {
            if (!_stats.IsActive(UpgradeEffect.Siege) || !state.IsPlanted)
            {
                return;
            }

            var stance = _stats.Stance;
            stance.DamageMultiplier *= _tuning.SiegeDamageMultiplier;
            stance.IsExplosive = true;
            stance.IsKnockbackImmune = true;
            stance.MoveScale = _stats.IsActive(UpgradeEffect.Unstoppable) ? _tuning.UnstoppableMoveScale : 0f;
        }

        private void RunAndGun(StanceState state)
        {
            if (_stats.IsActive(UpgradeEffect.RunAndGun) && state.IsMoving)
            {
                _stats.Stance.FireRateBonus += _tuning.RunGunFireRate;
                _stats.Stance.HeatReduction += _tuning.RunGunHeatReduction;
            }
        }

        private void BulletDancer(StanceState state)
        {
            if (_stats.IsActive(UpgradeEffect.BulletDancer) && state.HasDancerShots)
            {
                _stats.Stance.DamageMultiplier *= _tuning.DancerDamageMultiplier;
            }
        }
    }
}

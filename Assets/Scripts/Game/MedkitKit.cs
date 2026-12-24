using System;
using ALS.Combat;
using ALS.Core;
using ALS.Progression;
using ALS.UI;

namespace ALS.Game
{
    public class MedkitKit
    {
        private readonly MedkitStock _stock;
        private readonly Health _health;
        private readonly StoryHudView _hud;
        private readonly StoryEconomyData _economy;
        private readonly Cooldown _cooldown = new Cooldown();

        public MedkitKit(MedkitStock stock, Health health, StoryHudView hud, StoryEconomyData economy)
        {
            _stock = stock;
            _health = health;
            _hud = hud;
            _economy = economy;
        }

        public event Action Used;

        public void Bind()
        {
            _hud.MedkitPressed += OnPressed;
            _stock.Changed += Refresh;
            _health.Changed += (_, _) => Refresh();
            Refresh();
        }

        public void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
            _hud.SetMedkitCharge(_cooldown.Charge);
        }

        private bool CanUse()
        {
            return _cooldown.IsReady && _stock.Count > 0 && !_health.IsDead && _health.Current < _health.Max;
        }

        private void OnPressed()
        {
            if (!CanUse() || !_stock.TryUse())
            {
                return;
            }

            _health.Heal(HealRules.Amount(_health.Max, _economy.MedkitHealFraction));
            _cooldown.Start(_economy.MedkitCooldownSeconds);
            Used?.Invoke();
        }

        private void Refresh()
        {
            _hud.SetMedkits(_stock.Count, _health.Current < _health.Max);
        }
    }
}

using ALS.Combat;
using ALS.Enemies;
using ALS.Progression;
using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public class HudPresenter
    {
        private readonly HudRoot _hud;
        private readonly GameData _data;
        private bool _isStory;

        public HudPresenter(HudRoot hud, GameData data)
        {
            _hud = hud;
            _data = data;
        }

        public void Bind(Health playerHealth, WaveDirector director, BurrowSpawner spawner, BossSpawner bosses)
        {
            _hud.Health.SetHealth(playerHealth.Current, playerHealth.Max);
            _hud.Weapons.Select(0);
            for (var slot = 1; slot < _data.WeaponSlotCount; slot++)
            {
                _hud.Weapons.SetLocked(slot, true);
                _hud.Weapons.SetVisible(slot, WeaponSlotRules.IsShown(_hud.Weapons.IsLocked(slot)));
            }

            playerHealth.Changed += _hud.Health.SetHealth;
            director.WaveStarted += (wave, _) => ShowWave(wave);
            spawner.CrawlerDamaged += ShowDamage;
            bosses.Spawned += _hud.Boss.Show;
            bosses.HealthChanged += _hud.Boss.SetHealth;
            bosses.Damaged += ShowDamage;
            bosses.Died += (_, _) => _hud.Boss.Hide();
            bosses.Dismissed += _hud.Boss.Hide;
        }

        public void HideSurvival()
        {
            _isStory = true;
            _hud.Wave.gameObject.SetActive(false);
            _hud.Experience.Hide();
            _hud.Health.gameObject.SetActive(false);
            _hud.Weapons.gameObject.SetActive(false);
            _hud.Overheat.gameObject.SetActive(false);
        }

        public void BindHeat(HeatGauge heat)
        {
            heat.HeatChanged += value => _hud.Weapons.SetCooldown(0, value);
            heat.Overheated += () => _hud.Weapons.SetOverheated(0, true);
            heat.CooledDown += () => _hud.Weapons.SetOverheated(0, false);
        }

        public void BindExperience(ExperienceTracker tracker)
        {
            _hud.Experience.SetExperience(tracker.Progress, tracker.Level);
            tracker.ExperienceChanged += _hud.Experience.SetExperience;
        }

        public void ShowWave(int wave)
        {
            if (_isStory)
            {
                return;
            }

            _hud.Wave.SetWave(wave);
            _hud.Banner.Show(string.Format(_data.WaveBannerFormat, wave));
        }

        public void ShowDamage(DamageInfo info)
        {
            _hud.DamageNumbers.Show(info.Point, info.Amount, info.IsCrit);
        }
    }
}

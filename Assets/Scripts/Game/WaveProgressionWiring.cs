using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Map;
using ALS.Progression;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class WaveProgressionWiring
    {
        private readonly ProgressionData _data;
        private readonly HudRoot _hud;
        private readonly XpOrbField _orbs;
        private readonly Transform _player;

        public WaveProgressionWiring(ProgressionData data, HudRoot hud, XpOrbField orbs, Transform player)
        {
            _data = data;
            _hud = hud;
            _orbs = orbs;
            _player = player;
        }

        public LevelUpFlow Bind(
            GameStateMachine states,
            SessionServices services,
            Health health,
            HudPresenter presenter
        )
        {
            var tracker = new ExperienceTracker(new LevelCurve(_data.ToCurve()));
            var roller = new CardRoller(services.Random, _data.ToWeights());
            var effects = new UpgradeEffects(services.Stats, health);
            var levelUp = new LevelUpFlow(states, _hud, _data, roller);
            levelUp.Bind(tracker, effects);
            presenter.BindExperience(tracker);
            _orbs.Bind(tracker, services.Stats, _player, services.Spawner);
            return levelUp;
        }

        public void BindOrbs(BurrowSpawner burrows, BossSpawner bosses, PropField props, Health health) =>
            new OrbWiring(_orbs).Bind(burrows, bosses, props, health);
    }
}

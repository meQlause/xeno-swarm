using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Map;
using ALS.Progression;
using ALS.UI;

namespace ALS.Game
{
    public class WaveProgressionWiring
    {
        private readonly ProgressionData _data;
        private readonly HudRoot _hud;
        private readonly XpOrbField _orbs;
        private readonly ITargetSource _players;

        public WaveProgressionWiring(ProgressionData data, HudRoot hud, XpOrbField orbs, ITargetSource players)
        {
            _data = data;
            _hud = hud;
            _orbs = orbs;
            _players = players;
        }

        public WaveProgress Bind(
            GameStateMachine states,
            SessionServices services,
            Health health,
            HudPresenter presenter
        )
        {
            var tracker = new ExperienceTracker(new LevelCurve(_data.ToCurve()));
            var roller = new CardRoller(services.Random, _data.ToWeights());
            var effects = new UpgradeEffects(services.Stats, new[] { health });
            var levelUp = new LevelUpFlow(states, _hud, _data, roller);
            levelUp.Bind(tracker, effects);
            presenter.BindExperience(tracker);
            _orbs.Bind(tracker, services.Stats, _players, services.Spawner);
            return new WaveProgress(tracker, levelUp, services.Stats, _data);
        }

        public void BindOrbs(BurrowSpawner burrows, BossSpawner bosses, PropField props, Health health) =>
            new OrbWiring(_orbs).Bind(burrows, bosses, props, health);
    }
}

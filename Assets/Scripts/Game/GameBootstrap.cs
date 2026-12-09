using ALS.Audio;
using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Feedback;
using ALS.Map;
using ALS.Navigation;
using ALS.Player;
using ALS.Progression;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField]
        private PlayerController _player;

        [SerializeField]
        private HealthComponent _playerHealth;

        [SerializeField]
        private WeaponMount _weapon;

        [SerializeField]
        private PlayerRegen _regen;

        [SerializeField]
        private DodgeController _dodge;

        [SerializeField]
        private JumpController _jump;

        [SerializeField]
        private JetFx _jetFx;

        [SerializeField]
        private PlayerVisuals _visuals;

        [SerializeField]
        private LandingDust _landingDust;

        [SerializeField]
        private WeaponHeatFx _heatFx;

        [SerializeField]
        private XpOrbField _orbs;

        [SerializeField]
        private PropField _props;

        [SerializeField]
        private FlowFieldService _navigation;

        [SerializeField]
        private ProgressionData _progression;

        [SerializeField]
        private WaveData _waves;

        [SerializeField]
        private BurrowSpawner _burrows;

        [SerializeField]
        private BossSpawner _bosses;

        [SerializeField]
        private ChapterDirector _chapter;

        [SerializeField]
        private StoryKit _storyKit;

        [SerializeField]
        private HudRoot _hud;

        [SerializeField]
        private GameData _data;

        [SerializeField]
        private FeedbackData _feedback;

        [SerializeField]
        private CameraShaker _shaker;

        [SerializeField]
        private SfxPlayer _sfx;

        [SerializeField]
        private Footsteps _playerFootsteps;

        private RunFlow _flow;
        private Hitstop _hitstop;
        private TimeScaleController _scale;
        private LivingWorldWiring _livingWorld;

        private void Start()
        {
            var random = new UnityRandomSource();
            var spawner = new PrefabSpawner();
            var stats = new StatModifiers();
            _player.Bind(stats);
            _regen.Bind(stats);
            _dodge.Bind(stats);
            var services = new WeaponServices(new DamageRules(random), random, stats, Camera.main.transform);
            _weapon.Bind(_player, services, spawner);
            var settings = _waves.ToSettings();
            var rules = new WaveRules(settings);
            var director = new WaveDirector(rules, settings);
            _navigation.Bind(_player.transform);
            new NavigationWiring(_navigation).Bind(_props);
            var waveContext = new WaveContext(director, rules);
            _burrows.Bind(waveContext, _player.transform, spawner, _bosses.FireChapterAcid);
            _bosses.Bind(waveContext, _burrows, _player.transform, spawner);
            _props.Bind(_player.transform, _playerHealth, spawner);
            BindSession(director, new SessionServices(stats, random, spawner));
        }

        private void Update()
        {
            _flow.Tick(Time.deltaTime);
            _hitstop.Tick(Time.unscaledDeltaTime);
        }

        private void BindSession(WaveDirector director, SessionServices services)
        {
            var states = new GameStateMachine();
            _scale = new TimeScaleController();
            TimeScaleDriver.Bind(states, _scale);
            _hitstop = new Hitstop(_scale, _feedback.HitstopScale);
            var feedback = new FeedbackWiring(_hitstop, _shaker, _feedback);
            feedback.Bind(_weapon, _playerHealth.Health, _props, _bosses);
            feedback.BindUnits(_burrows, _storyKit != null ? _storyKit.Heavy : null);
            feedback.BindDodge(_dodge, _landingDust, _jetFx.Roll);
            feedback.BindJump(_jump, _landingDust, _jetFx);
            _jetFx.Bind(services.Spawner, _feedback.DustPoolSize);
            _landingDust.Bind(services.Spawner, _feedback.DustPoolSize);
            _heatFx.Bind(services.Spawner);
            HeatWiring.Bind(_weapon.Heat, _heatFx, _visuals, _hud);
            new PlayerWiring(_hud).Bind(_weapon, _visuals, _dodge, _jump);
            BindAudio(states, director, services.Random);
            _flow = new RunFlow(states, new SessionStats(), _hud, _data);
            _flow.Bind(_playerHealth.Health, director, _burrows, _bosses);
            var presenter = new HudPresenter(_hud, _data);
            presenter.Bind(_playerHealth.Health, director, _burrows, _bosses);
            presenter.BindHeat(_weapon.Heat);
            BindProgression(states, presenter, services);
            BindStory(presenter, services, states);
        }

        private void OnDestroy() => _livingWorld?.Release();

        private void BindStory(HudPresenter presenter, SessionServices services, GameStateMachine states)
        {
            if (_chapter == null)
            {
                return;
            }

            presenter.HideSurvival();
            var scene = new SkillScene(_player, _dodge, _playerHealth, _weapon);
            var world = new SkillWorld(_burrows, _bosses, _chapter, _scale);
            _chapter.Bind(world, _navigation, _hud.Banner, _data.CheckpointBanner);
            var outputs = new SkillOutputs(_sfx, _shaker, _hud.Banner, _visuals.Bodies);
            new StoryWiring(_storyKit, _flow, services, states).Bind(scene, world, outputs);
            StoryRadar.Attach(_hud.PauseButton.transform.parent, world, _player.transform, Camera.main);
        }

        private void BindAudio(GameStateMachine states, WaveDirector director, IRandomSource random)
        {
            _sfx.Bind(random);
            _playerFootsteps.Bind(_sfx);
            var audio = new AudioWiring(_sfx);
            audio.BindPlayer(_weapon, _playerHealth.Health, states);
            audio.BindSession(_props, _orbs, _dodge, _jump);
            audio.BindEnemies(_burrows, director, _bosses);
        }

        private void BindProgression(GameStateMachine states, HudPresenter presenter, SessionServices services)
        {
            if (_chapter != null)
            {
                _orbs.enabled = false;
                return;
            }

            _livingWorld = LivingWorldWiring.BindWave(_player.transform);
            var tracker = new ExperienceTracker(new LevelCurve(_progression.ToCurve()));
            var roller = new CardRoller(services.Random, _progression.ToWeights());
            var effects = new UpgradeEffects(services.Stats, _playerHealth.Health);
            new LevelUpFlow(states, _hud, _progression, roller).Bind(tracker, effects);
            presenter.BindExperience(tracker);
            _orbs.Bind(tracker, services.Stats, _player.transform, services.Spawner);
            new OrbWiring(_orbs).Bind(_burrows, _bosses, _props, _playerHealth.Health);
        }
    }
}

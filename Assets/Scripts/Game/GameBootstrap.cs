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
        private readonly TimeScaleController _scale = new TimeScaleController();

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

        private Hitstop _hitstop;
        private LivingWorldWiring _livingWorld;
        private WaveDirector _director;

        public PlayerTargets Targets { get; } = new PlayerTargets();
        public WaveProgress Progress { get; private set; }
        public RunFlow Flow { get; private set; }

        private void Start()
        {
            Targets.Add(_player.transform);
            var services = new SessionServices(new StatModifiers(), new UnityRandomSource(), new PrefabSpawner());
            var playerWiring = new PlayerWiring(_hud, _jetFx, _landingDust, _heatFx);
            services.BindPlayer(_player, _regen, _dodge);
            playerWiring.BindPools(services.Spawner, _feedback.DustPoolSize);
            var damage = new DamageRules(services.Random);
            var weaponServices = new WeaponServices(damage, services.Random, services.Stats, Camera.main.transform);
            _weapon.Bind(_player, weaponServices, services.Spawner);
            var waveContext = new WaveContext(_waves.ToSettings());
            _director = waveContext.Director;
            Targets.CountChanged += count => _director.PlayerCount = count;
            new NavigationWiring(_navigation).Bind(_props, Targets);
            _burrows.Bind(waveContext, Targets, services.Spawner, _bosses.FireChapterAcid);
            _bosses.Bind(waveContext, _burrows, Targets, services.Spawner);
            _props.Bind(_player.transform, _playerHealth, services.Spawner);
            BindSession(services, playerWiring);
        }

        private void Update()
        {
            Flow.Tick(Time.deltaTime);
            _hitstop.Tick(Time.unscaledDeltaTime);
        }

        private void BindSession(SessionServices services, PlayerWiring playerWiring)
        {
            var states = new GameStateMachine();
            TimeScaleDriver.Bind(states, _scale);
            _hitstop = new Hitstop(_scale, _feedback.HitstopScale);
            var feedback = new FeedbackWiring(_hitstop, _shaker, _feedback);
            feedback.Bind(_weapon, _playerHealth.Health, _props, _bosses);
            var waveHeavy = TryGetComponent<WaveArsenal>(out var arsenal) ? arsenal.HeavyMount : null;
            new NoiseWiring(_burrows).BindPlayer(_weapon, _playerHealth.Health);
            feedback.BindUnits(_burrows, _storyKit != null ? _storyKit.Heavy : waveHeavy);
            feedback.BindDodge(_dodge, _landingDust, _jetFx.Roll);
            feedback.BindJump(_jump, _landingDust, _jetFx);
            HeatWiring.Bind(_weapon.Heat, _heatFx, _visuals, _hud);
            playerWiring.Bind(_weapon, _visuals, _dodge, _jump);
            BindAudio(states, services.Random);
            Flow = new RunFlow(states, new SessionStats(), _hud, _data);
            Flow.Bind(_playerHealth.Health, _director, _burrows, _bosses);
            var presenter = new HudPresenter(_hud, _data);
            presenter.Bind(_playerHealth.Health, _director, _burrows, _bosses);
            presenter.BindHeat(_weapon.Heat);
            BindProgression(states, presenter, services);
            BindStory(presenter, services, states);
        }

        private void OnDestroy() => _livingWorld?.Release();

        private void BindStory(HudPresenter presenter, SessionServices services, GameStateMachine states)
        {
            if (_chapter != null)
            {
                presenter.HideSurvival();
                var scene = new SkillScene(_player, _dodge, _playerHealth, _weapon);
                var world = new SkillWorld(_burrows, _bosses, _chapter, _scale);
                _chapter.Bind(world, _navigation, _hud.Banner, _data.CheckpointBanner);
                var outputs = new SkillOutputs(_sfx, _shaker, _hud.Banner, _visuals.Bodies);
                new StoryWiring(_storyKit, Flow, services, states).Bind(scene, world, outputs);
                StoryRadar.Attach(_hud.PauseButton.transform.parent, world, _player.transform, _navigation);
            }
        }

        private void BindAudio(GameStateMachine states, IRandomSource random)
        {
            _sfx.Bind(random);
            _playerFootsteps.Bind(_sfx);
            var audio = new AudioWiring(_sfx);
            audio.BindPlayer(_weapon, _playerHealth.Health, states);
            audio.BindSession(_props, _orbs, _dodge, _jump);
            audio.BindEnemies(_burrows, _director, _bosses);
        }

        private void BindProgression(GameStateMachine states, HudPresenter presenter, SessionServices services)
        {
            if (_chapter != null)
            {
                _orbs.enabled = false;
                return;
            }

            _livingWorld = LivingWorldWiring.BindWave(_player.transform);
            var wiring = new WaveProgressionWiring(_progression, _hud, _orbs, Targets);
            Progress = wiring.Bind(states, services, _playerHealth.Health, presenter);
            wiring.BindOrbs(_burrows, _bosses, _props, _playerHealth.Health);
            if (TryGetComponent<WaveArsenal>(out var arsenal) && arsenal.IsReady)
            {
                var waveWeapons = arsenal.CreateFlow(services, _player, _hud);
                waveWeapons.BindCombat(_weapon, _visuals, _shaker, _sfx);
                waveWeapons.BindWorld(_director, _burrows, _bosses, _navigation);
                Progress.LevelUp.BindWeaponChoice(waveWeapons.Choice);
            }
        }
    }
}

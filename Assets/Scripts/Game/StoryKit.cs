using ALS.Audio;
using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Feedback;
using ALS.Player;
using ALS.Progression;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class StoryKit : MonoBehaviour
    {
        [SerializeField]
        private SkillTree _tree;

        [SerializeField]
        private WeaponUpgradeTrack[] _tracks;

        [SerializeField]
        private StoryEconomyData _economy;

        [SerializeField]
        private PickupField _scrapField;

        [SerializeField]
        private PickupField _emberField;

        [SerializeField]
        private StoryUi _ui;

        [SerializeField]
        private SkillTuning _tuning;

        [SerializeField]
        private ActiveSkillData _active;

        [SerializeField]
        private SkillFx _fx;

        private StoryPickups _pickups;
        private SkillKit _skills;
        private ChapterDirector _chapter;
        private SessionServices _services;
        private HealthComponent _player;
        private TimeScaleController _scale;

        public void Bind(
            ChapterDirector chapter,
            SessionServices services,
            GameStateMachine states,
            HealthComponent player
        )
        {
            _chapter = chapter;
            _services = services;
            _player = player;
            var defs = new StoryDefinitions(_tree, _tracks, _economy);
            var ledgers = new StoryLedgers(defs, chapter.Progress.Inventory);
            var stats = new StoryStats(defs, ledgers, services.Stats, player.Health);
            stats.Apply();
            ledgers.Skills.Changed += stats.Apply;
            ledgers.Upgrades.Changed += stats.Apply;
            var presenter = new SkillScreenPresenter(_ui.Screen, defs, ledgers);
            var flow = new WorkbenchFlow(states, _ui, chapter, presenter);
            flow.Bind(FindObjectsByType<Workbench>(), player.transform);
            BindPickups(defs, ledgers.Wallet, services, player.transform);
            _pickups.BindPlaced(FindObjectsByType<PlacedPickup>(), chapter.Progress, player.transform, services.Stats);
        }

        public void BindWorld(BurrowSpawner burrows, BossSpawner bosses, TimeScaleController scale)
        {
            _pickups.BindDrops(burrows, bosses);
            _scale = scale;
            _fx.Bind(_tuning.EffectPoolSize, _services.Spawner);
            var world = new SkillWorld(burrows, bosses, _chapter, scale);
            _skills = new SkillKit(
                new SkillRig(_services.Stats, FindScene(), world, FindFeedback()),
                _tuning,
                _active,
                _ui.Hud
            );
            _skills.Bind();
        }

        private void Update()
        {
            if (_skills != null)
            {
                _skills.Tick(Time.deltaTime, _scale.Current > 0f ? Time.unscaledDeltaTime : 0f);
            }
        }

        private SkillScene FindScene()
        {
            return new SkillScene(
                FindAnyObjectByType<PlayerController>(),
                FindAnyObjectByType<DodgeController>(),
                _player,
                FindAnyObjectByType<WeaponMount>()
            );
        }

        private SkillFeedback FindFeedback()
        {
            var banner = FindAnyObjectByType<HudRoot>().Banner;
            return new SkillFeedback(
                FindAnyObjectByType<SfxPlayer>(),
                FindAnyObjectByType<CameraShaker>(),
                banner,
                _fx
            );
        }

        private void BindPickups(StoryDefinitions defs, Wallet wallet, SessionServices services, Transform player)
        {
            _scrapField.Bind(wallet, services.Stats, player, services.Spawner);
            _emberField.Bind(wallet, services.Stats, player, services.Spawner);
            _pickups = new StoryPickups(defs, wallet, services.Random, new[] { _scrapField, _emberField });
            _pickups.BindHud(_ui.Hud);
        }
    }
}

using ALS.Audio;
using ALS.Combat;
using ALS.Core;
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
        private WeaponCatalog _catalog;

        [SerializeField]
        private HeavyMount _heavy;

        [SerializeField]
        private HeavyPickup _dropPrefab;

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
        private HealPickupField _healField;

        [SerializeField]
        private ParticleSystem _barrelBlast;

        [SerializeField]
        private ParticleSystem _hatchBurst;

        [SerializeField]
        private SkillFx _fx;

        private StoryPickups _pickups;
        private HeavyPickups _heavyPickups;
        private StoryLedgers _ledgers;
        private StoryProgress _progress;
        private SkillKit _skills;
        private SessionServices _services;
        private TimeScaleController _scale;
        private MedkitKit _medkits;
        private BreakableEffects _breakables;
        private LootWiring _loot;

        public void Bind(
            ChapterDirector chapter,
            SessionServices services,
            GameStateMachine states,
            HealthComponent player
        )
        {
            _services = services;
            var defs = new StoryDefinitions(_tree, _tracks, _economy, _catalog);
            var ledgers = new StoryLedgers(defs, chapter.Progress.Inventory);
            var stats = new StoryStats(defs, ledgers, services.Stats, player.Health);
            stats.Apply();
            ledgers.Skills.Changed += stats.Apply;
            ledgers.Upgrades.Changed += stats.Apply;
            ledgers.Loadout.ActiveChanged += stats.Apply;
            _ledgers = ledgers;
            _progress = chapter.Progress;
            var presenter = new SkillScreenPresenter(_ui.Screen, defs, ledgers, services.Stats);
            var flow = new WorkbenchFlow(states, _ui, chapter, presenter);
            flow.Bind(FindObjectsByType<Workbench>(), player.transform);
            BindPickups(defs, ledgers.Wallet, services, player.transform);
            _pickups.BindPlaced(FindObjectsByType<PlacedPickup>(), chapter.Progress, player.transform, services.Stats);
        }

        public void BindWorld(SkillScene scene, SkillWorld world, SkillOutputs outputs)
        {
            _pickups.BindDrops(world.Burrows, world.Bosses);
            _scale = world.Scale;
            _fx.Bind(_tuning, _services.Spawner, outputs.Bodies);
            var feedback = new SkillFeedback(outputs.Sfx, outputs.Shaker, outputs.Banner, _fx);
            _skills = new SkillKit(new SkillRig(_services.Stats, scene, world, feedback), _tuning, _active, _ui.Hud);
            _skills.Bind();
            BindHealing(scene, world, outputs);
            BindLoot(scene, world, outputs);
            BindHeavy(scene, outputs);
        }

        private void Update()
        {
            if (_skills != null)
            {
                _skills.Tick(Time.deltaTime, _scale.Current > 0f ? Time.unscaledDeltaTime : 0f);
            }

            if (_medkits != null)
            {
                _medkits.Tick(Time.deltaTime);
                _breakables.Recycle();
            }
        }

        private void BindHealing(SkillScene scene, SkillWorld world, SkillOutputs outputs)
        {
            var health = scene.Health.Health;
            HealthWiring.Bind(world.Chapter, health, _ledgers.Medkits, _economy);
            _medkits = new MedkitKit(_ledgers.Medkits, health, _ui.Hud, _economy);
            _medkits.Used += () => outputs.Sfx.Play(SoundId.BraceReady);
            _medkits.Bind();
        }

        private void BindLoot(SkillScene scene, SkillWorld world, SkillOutputs outputs)
        {
            var player = scene.Health.transform;
            _healField.Bind(scene.Health.Health, player, _services.Spawner);
            _breakables = new BreakableEffects(_services.Spawner, outputs.Sfx, _barrelBlast, _hatchBurst);
            var actors = new LootActors(player, scene.Health, _services.Random, world.Burrows);
            var drops = new LootDrops(_scrapField, _healField);
            _loot = new LootWiring(world.Chapter.Progress, actors, _breakables, drops);
            _loot.Bind();
        }

        private void OnDestroy()
        {
            _loot?.Release();
        }

        private void BindHeavy(SkillScene scene, SkillOutputs outputs)
        {
            var random = _services.Random;
            var weapons = new WeaponServices(new DamageRules(random), random, _services.Stats, Camera.main.transform);
            var rig = new HeavyRig(scene.Player, weapons, _services.Spawner, scene.Weapon.Muzzle);
            _heavy.Bind(rig, _ledgers.Loadout);
            HeavyWiring.Bind(_ledgers.Loadout, scene.Weapon, _heavy, outputs.Sfx);
            _heavyPickups = new HeavyPickups(_catalog, _ledgers.Loadout, _dropPrefab, _services.Spawner);
            _heavyPickups.BindPlaced(FindObjectsByType<HeavyPickup>(), _progress, scene.Player.transform);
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

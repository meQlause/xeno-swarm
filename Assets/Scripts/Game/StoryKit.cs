using ALS.Audio;
using ALS.Combat;
using ALS.Core;
using ALS.Map;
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
        private AmmoPickup _ammoPrefab;

        [SerializeField]
        private HeavyFeel _heavyFeel;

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

        [SerializeField]
        private ItemPickupField _itemField;

        [SerializeField]
        private LootTuning _lootTuning;

        [SerializeField]
        private PropData _grenadeBlast;

        private StoryPickups _pickups;
        private HeavyKit _heavyKit;
        private StoryDefinitions _defs;
        private StoryLedgers _ledgers;
        private StoryProgress _progress;
        private SkillKit _skills;
        private SessionServices _services;
        private TimeScaleController _scale;
        private MedkitKit _medkits;
        private BreakableEffects _breakables;
        private LootWiring _loot;
        private HazardWiring _hazards;
        private ItemKit _items;
        private StoryVitalsHud _vitals;
        private LivingWorldWiring _livingWorld;

        public HeavyMount Heavy => _heavy;

        public void Bind(ChapterDirector chapter, SessionServices services, GameStateMachine states, HealthComponent hp)
        {
            _services = services;
            _defs = new StoryDefinitions(_tree, _tracks, _economy, _catalog);
            _ledgers = new StoryLedgers(_defs, chapter.Progress.Inventory);
            var stats = new StoryStats(_defs, _ledgers, services.Stats, hp.Health);
            stats.Apply();
            _ledgers.Skills.Changed += stats.Apply;
            _ledgers.Upgrades.Changed += stats.Apply;
            _ledgers.Loadout.ActiveChanged += stats.Apply;
            _progress = chapter.Progress;
            var presenter = new SkillScreenPresenter(_ui.Screen, _defs, _ledgers, services.Stats);
            var flow = new WorkbenchFlow(states, _ui, chapter, presenter);
            flow.Bind(FindObjectsByType<Workbench>(), hp.transform);
            BindPickups(_defs, _ledgers.Wallet, services, hp.transform);
            _pickups.BindPlaced(FindObjectsByType<PlacedPickup>(), chapter.Progress, hp.transform, services.Stats);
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
            BindHeavy(scene, outputs);
            MeleeWiring.Bind(scene, outputs, _ui.Hud);
            BindLoot(scene, world, outputs);
            _livingWorld = LivingWorldWiring.BindStory(scene.Health.transform, _scrapField);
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

            _heavyKit?.Tick();
            _items?.Tick(Time.deltaTime);
        }

        private void BindHealing(SkillScene scene, SkillWorld world, SkillOutputs outputs)
        {
            var health = scene.Health.Health;
            HealthWiring.Bind(world.Chapter, health, _ledgers.Medkits, _economy);
            world.Chapter.Respawned += () => _ledgers.Loadout.Pistol.Secure(_economy.RespawnAmmoFraction);
            world.Chapter.CheckpointReached += () => outputs.Sfx.Play(SoundId.CheckpointSaved);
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
            var fields = new LootFields(_scrapField, _emberField, _healField, _itemField);
            var drops = new LootDrops(fields, _heavyKit.DropAmmo, world.Burrows.SpawnAt);
            var itemAssets = new ItemAssets(_itemField, _lootTuning, _grenadeBlast);
            _items = new ItemKit(itemAssets, _ui.Hud.transform, _breakables);
            _items.Bind(scene, outputs, _ledgers, _services);
            _loot = new LootWiring(world.Chapter.Progress, actors, _breakables, drops);
            _loot.Bind();
            var context = new HazardContext(_breakables.Blast, player, scene.Health, scene.Health.Health);
            _hazards = new HazardWiring(context, scene, _breakables, _ledgers.Wallet);
            _hazards.Bind();
        }

        private void OnDestroy()
        {
            _loot?.Release();
            _hazards?.Release();
            _heavyKit?.Release();
            _vitals?.Release();
            _livingWorld?.Release();
        }

        private void BindHeavy(SkillScene scene, SkillOutputs outputs)
        {
            _ui.Hud.Heavy.SetVisible(false);
            _vitals = new StoryVitalsHud(StoryVitalsView.Create(_ui.Hud.transform), scene.Health.Health);
            _vitals.Bind();
            var hud = new HeavyHud(StoryWeaponHudView.Create(_ui.Hud.transform), _defs.Catalog, _ledgers.Loadout);
            var assets = new HeavyAssets(_heavy, _dropPrefab, _ammoPrefab, _heavyFeel);
            _heavyKit = new HeavyKit(assets, _defs, _ledgers, hud);
            _heavyKit.Bind(scene, outputs, _services, _progress);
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

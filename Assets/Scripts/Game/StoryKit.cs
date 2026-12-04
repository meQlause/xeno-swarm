using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Progression;
using ALS.UI;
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

        private StoryPickups _pickups;

        public void Bind(
            ChapterDirector chapter,
            SessionServices services,
            GameStateMachine states,
            HealthComponent player
        )
        {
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

        public void BindDrops(BurrowSpawner burrows, BossSpawner bosses)
        {
            _pickups.BindDrops(burrows, bosses);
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

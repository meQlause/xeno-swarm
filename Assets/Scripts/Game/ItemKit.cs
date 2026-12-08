using ALS.Core;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class ItemKit
    {
        private readonly ItemAssets _assets;
        private readonly Transform _hudRoot;
        private readonly BreakableEffects _effects;
        private BuffKit _buffs;
        private GrenadeKit _grenades;

        public ItemKit(ItemAssets assets, Transform hudRoot, BreakableEffects effects)
        {
            _assets = assets;
            _hudRoot = hudRoot;
            _effects = effects;
        }

        public void Bind(SkillScene scene, SkillOutputs outputs, StoryLedgers ledgers, SessionServices services)
        {
            var hud = ExtrasHudView.Create(_hudRoot);
            _buffs = new BuffKit(services.Stats, scene.Health.Health, _assets.Tuning);
            _buffs.Ticked += hud.SetBuff;
            var collector = new ItemCollector(_buffs, ledgers, _assets.Tuning, outputs.Banner);
            var player = scene.Health.transform;
            _assets.Field.Bind(player, services.Spawner);
            _assets.Field.Collected += collector.Collect;
            _assets.Field.Collected += _ => _grenades.Refresh();
            var parts = new GrenadeParts(player, _effects, _assets.BlastData);
            _grenades = new GrenadeKit(ledgers.Inventory, hud, _assets.Tuning, parts);
            _grenades.Bind();
        }

        public void Tick(float deltaTime)
        {
            _buffs.Tick(deltaTime);
            _grenades.Tick(deltaTime);
        }
    }
}

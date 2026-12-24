using ALS.Combat;
using ALS.Core;
using ALS.Player;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class HeavyKit
    {
        private readonly HeavyAssets _assets;
        private readonly StoryDefinitions _defs;
        private readonly StoryLedgers _ledgers;
        private readonly HeavyHud _hud;
        private HeavyPickups _pickups;
        private AmmoPickups _ammo;

        public HeavyKit(HeavyAssets assets, StoryDefinitions defs, StoryLedgers ledgers, HeavyHud hud)
        {
            _assets = assets;
            _defs = defs;
            _ledgers = ledgers;
            _hud = hud;
        }

        public void Bind(SkillScene scene, SkillOutputs outputs, SessionServices services, StoryProgress progress)
        {
            var loadout = _ledgers.Loadout;
            var random = services.Random;
            var weapons = new WeaponServices(new DamageRules(random), random, services.Stats, Camera.main.transform);
            var rig = new HeavyRig(scene.Player, weapons, services.Spawner, scene.Weapon.Muzzle);
            scene.Weapon.BindAmmo(loadout, _defs.Catalog.PistolReloadSeconds);
            _assets.Mount.Bind(rig, loadout);
            var models = scene.Weapon.transform.parent.GetComponentInChildren<HeavyModels>(true);
            var look = new HeavyPresentation(_assets.Feel, outputs.Sfx, outputs.Shaker, models);
            HeavyWiring.Bind(loadout, scene.Weapon, _assets.Mount, look);
            HeavyWiring.BindVisuals(
                loadout,
                scene.Weapon,
                _assets.Mount,
                scene.Player.GetComponentInChildren<PlayerVisuals>(true)
            );
            _pickups = new HeavyPickups(_defs.Catalog, loadout, _assets.Drop, services.Spawner);
            _pickups.Bind(progress, scene.Player.transform);
            _ammo = new AmmoPickups(loadout, scene.Player.transform, _assets.Ammo, services.Spawner);
            _ammo.Bind(progress);
            _hud.Bind(scene.Weapon, _assets.Mount, scene.Player);
        }

        public void Tick()
        {
            _hud.Tick();
        }

        public void DropAmmo(Vector3 position)
        {
            _ammo.Drop(position);
        }

        public void Release()
        {
            _pickups?.Release();
            _ammo?.Release();
            _hud.Release();
        }
    }
}

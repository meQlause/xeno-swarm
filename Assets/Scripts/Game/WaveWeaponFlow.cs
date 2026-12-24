using System;
using ALS.Audio;
using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Feedback;
using ALS.Map;
using ALS.Navigation;
using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class WaveWeaponFlow
    {
        private const float PodLandShake = 0.25f;

        private readonly WaveArsenal _arsenal;
        private readonly SessionServices _services;
        private readonly PlayerController _player;
        private readonly HudRoot _hud;
        private readonly WeaponLoadout _loadout;
        private readonly WaveWeaponPool _pool;
        private readonly WaveWeaponChoice _choice;

        private HeavyHud _heavyHud;
        private AmmoPickups _ammoPickups;
        private SupplyDropPod _pod;
        private WaveDirector _director;
        private BurrowSpawner _burrows;
        private FlowFieldService _navigation;
        private CameraShaker _shaker;
        private bool _isCoop;

        public WaveWeaponFlow(WaveArsenal arsenal, SessionServices services, PlayerController player, HudRoot hud)
        {
            _arsenal = arsenal;
            _services = services;
            _player = player;
            _hud = hud;
            _loadout = new WeaponLoadout(new StoryInventory());
            _loadout.SetPistolCapacity(arsenal.Catalog.PistolMagazineSize, arsenal.PistolMaxReserve);
            _pool = new WaveWeaponPool(arsenal.Catalog, services.Random);
            _choice = new WaveWeaponChoice(_pool, _loadout, CurrentWave, arsenal.WeaponCardIcon);
            _choice.WeaponEquipped += OnWeaponEquipped;
        }

        public WaveWeaponChoice Choice => _choice;

        public WeaponLoadout Loadout => _loadout;

        public SupplyDropPod Pod => _pod;

        public bool IsWalkable(Vector3 point) => _navigation == null || _navigation.IsWalkableAt(point);

        public void EnterCoop()
        {
            _isCoop = true;
            _director.WaveCleared -= OnWaveCleared;
            _burrows.CrawlerDied -= OnCrawlerDied;
        }

        public void BindCombat(WeaponMount weapon, PlayerVisuals visuals, CameraShaker shaker, SfxPlayer sfx)
        {
            _shaker = shaker;
            weapon.BindAmmo(_loadout, _arsenal.Catalog.PistolReloadSeconds);
            var cameraTransform = Camera.main != null ? Camera.main.transform : null;
            var rules = new DamageRules(_services.Random);
            var weapons = new WeaponServices(rules, _services.Random, _services.Stats, cameraTransform);
            var rig = new HeavyRig(_player, weapons, _services.Spawner, weapon.Muzzle);
            _arsenal.HeavyMount.Bind(rig, _loadout);
            var models =
                _arsenal.HeavyModels != null
                    ? _arsenal.HeavyModels
                    : weapon.transform.parent.GetComponentInChildren<HeavyModels>(true);
            var look = new HeavyPresentation(_arsenal.HeavyFeel, sfx, shaker, models);
            HeavyWiring.Bind(_loadout, weapon, _arsenal.HeavyMount, look);
            HeavyWiring.BindVisuals(_loadout, weapon, _arsenal.HeavyMount, visuals);
            MeleeWiring.Bind(_player, weapon, shaker);
            BindHud(weapon);
            if (_arsenal.AmmoPrefab != null)
            {
                _ammoPickups = new AmmoPickups(_loadout, _player.transform, _arsenal.AmmoPrefab, _services.Spawner);
            }
        }

        public void BindWorld(WaveDirector director, BurrowSpawner burrows, BossSpawner bosses, FlowFieldService nav)
        {
            _director = director;
            _burrows = burrows;
            _navigation = nav;
            director.WaveCleared += OnWaveCleared;
            burrows.CrawlerDied += OnCrawlerDied;
            if (_arsenal.PodPrefab != null)
            {
                _pod = _services.Spawner.Spawn(_arsenal.PodPrefab);
                _pod.Bind(_services.Spawner);
                _pod.gameObject.SetActive(false);
                _pod.Landed += OnPodLanded;
            }

            var radar = WaveRadar.Attach(_hud.PauseButton.transform.parent, _player.transform, nav);
            radar.BindTargets(_pod, bosses, burrows);
        }

        public void Tick()
        {
            _heavyHud?.Tick();
            if (_pod != null && !_isCoop && _pod.gameObject.activeSelf)
            {
                _pod.Tick(_player.transform.position);
            }
        }

        public void Release()
        {
            _heavyHud?.Release();
            _ammoPickups?.Release();
            _choice.WeaponEquipped -= OnWeaponEquipped;
            if (_director != null)
            {
                _director.WaveCleared -= OnWaveCleared;
            }

            if (_burrows != null)
            {
                _burrows.CrawlerDied -= OnCrawlerDied;
            }

            if (_pod != null)
            {
                _pod.Landed -= OnPodLanded;
            }
        }

        private int CurrentWave() => Math.Max(1, _director != null ? _director.Wave : 1);

        private void BindHud(WeaponMount weapon)
        {
            _hud.Weapons.gameObject.SetActive(false);
            _hud.Overheat.gameObject.SetActive(false);
            var view = StoryWeaponHudView.Create(_hud.PauseButton.transform.parent);
            _heavyHud = new HeavyHud(view, _arsenal.Catalog, _loadout);
            _heavyHud.Bind(weapon, _arsenal.HeavyMount, _player);
        }

        private void OnWaveCleared(int waveCleared)
        {
            _loadout.RefillPistol();
            if (!WavePodRules.ShouldSpawnPod(waveCleared, _arsenal.PodWaveInterval) || _pod == null)
            {
                return;
            }

            var picked = _pool.Pick(waveCleared + 1, _loadout.HeavyId);
            if (picked == null)
            {
                return;
            }

            var range = new Vector2(_arsenal.PodMinRadius, _arsenal.PodMaxRadius);
            Func<Vector3, bool> walkable = _navigation != null ? _navigation.IsWalkableAt : null;
            var landing = WavePodRules.PickPodPosition(_player.transform.position, range, walkable, _services.Random);
            _pod.gameObject.SetActive(true);
            _pod.Launch(landing, picked.WeaponId, _arsenal.FindPodModel(picked.WeaponId), OnPodCollected);
            _hud.Banner.Show("SUPPLY DROP: " + picked.Title.ToUpperInvariant());
        }

        private void OnPodLanded(Vector3 position) => _shaker?.Shake(PodLandShake);

        private void OnPodCollected(string weaponId)
        {
            var data = _arsenal.Catalog.Find(weaponId);
            WaveWeaponChoice.EquipWeapon(_loadout, data);
            if (data != null)
            {
                _hud.Banner.Show("EQUIPPED: " + data.Title.ToUpperInvariant());
            }
        }

        private void OnWeaponEquipped(HeavyWeaponData weapon) =>
            _hud.Banner.Show("EQUIPPED: " + weapon.Title.ToUpperInvariant());

        private void OnCrawlerDied(Vector3 position)
        {
            var roll = _services.Random.NextValue();
            if (
                _ammoPickups != null
                && WavePodRules.ShouldDropAmmo(_loadout, _arsenal.AmmoDropChance, _arsenal.LowAmmoShare, roll)
            )
            {
                _ammoPickups.Drop(position);
            }
        }
    }
}

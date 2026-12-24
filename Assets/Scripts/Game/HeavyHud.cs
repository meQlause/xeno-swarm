using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class HeavyHud
    {
        private readonly StoryWeaponHudView _view;
        private readonly WeaponCatalog _catalog;
        private readonly WeaponLoadout _loadout;
        private WeaponMount _pistol;
        private HeavyMount _heavy;
        private ReloadDial _dial;
        private WeaponSwapHud _swap;

        public HeavyHud(StoryWeaponHudView view, WeaponCatalog catalog, WeaponLoadout loadout)
        {
            _view = view;
            _catalog = catalog;
            _loadout = loadout;
        }

        private ReloadClock ActiveReload => _loadout.IsHeavyActive ? _heavy.Reload : _pistol.Reload;

        public void Bind(WeaponMount pistol, HeavyMount heavy, PlayerController player)
        {
            _pistol = pistol;
            _heavy = heavy;
            var dial = ReloadDialView.Create(_view.transform.parent, Camera.main, player.transform);
            _dial = new ReloadDial(dial, player);
            _swap = new WeaponSwapHud(_catalog, _loadout, player, _view);
            _view.ReloadPressed += OnReloadPressed;
            _loadout.ActiveChanged += Refresh;
            _loadout.AmmoChanged += Refresh;
            Refresh();
        }

        public void Release()
        {
            _swap.Release();
            _view.ReloadPressed -= OnReloadPressed;
            _loadout.ActiveChanged -= Refresh;
            _loadout.AmmoChanged -= Refresh;
        }

        public void Tick()
        {
            UpdateGauge();
            _dial.Tick(ActiveReload);
            _swap.Tick(ActiveReload.IsRunning);
        }

        private void OnReloadPressed()
        {
            if (!_loadout.IsHeavyActive)
            {
                _pistol.RequestReload();
            }
        }

        private void Refresh()
        {
            var data = _loadout.IsHeavyActive ? _catalog.Find(_loadout.HeavyId) : null;
            _view.SetWeapon(data != null ? data.Title : _catalog.PistolTitle);
            _view.SetAmmo(_loadout.ActiveMagazine, _loadout.ActiveReserve, _loadout.ActiveMagazineSize);
        }

        private void UpdateGauge()
        {
            if (ActiveReload.IsRunning)
            {
                _view.ShowBusy(ActiveReload.Progress);
                return;
            }

            if (_heavy.IsChargeShown || _heavy.IsSpinningNow)
            {
                _view.ShowBusy(_heavy.IsChargeShown ? _heavy.ChargeFraction : _heavy.SpinProgress);
                return;
            }

            _view.ShowRounds();
        }
    }
}

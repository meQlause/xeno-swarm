using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class HeavyHud
    {
        private const int StatusNone = 0;
        private const int StatusReloading = 1;
        private const int StatusEmpty = 2;
        private const string ReloadingText = "RELOADING";
        private const string NoAmmoText = "NO AMMO";

        private readonly StoryWeaponHudView _view;
        private readonly WeaponCatalog _catalog;
        private readonly WeaponLoadout _loadout;
        private WeaponMount _pistol;
        private HeavyMount _heavy;
        private ReloadDial _dial;
        private int _status = -1;
        private bool _isChargeShown;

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
            _view.SwapPressed += OnSwapPressed;
            _view.ReloadPressed += OnReloadPressed;
            _loadout.ActiveChanged += Refresh;
            _loadout.AmmoChanged += Refresh;
            Refresh();
        }

        public void Release()
        {
            _view.SwapPressed -= OnSwapPressed;
            _view.ReloadPressed -= OnReloadPressed;
            _loadout.ActiveChanged -= Refresh;
            _loadout.AmmoChanged -= Refresh;
        }

        public void Tick()
        {
            UpdateStatus();
            UpdateCharge();
            _view.SetReloadProgress(ActiveReload.Progress);
            _dial.Tick(ActiveReload);
        }

        private void OnSwapPressed()
        {
            _loadout.Toggle();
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
            var title = data != null ? data.Title : _catalog.PistolTitle;
            var category = data != null ? data.Category : _catalog.PistolCategory;
            _view.SetCategory(WeaponCategoryLabel.Format(category));
            _view.SetWeapon(title, _loadout.HasHeavy);
            _view.SetAmmo(_loadout.ActiveMagazine, _loadout.ActiveReserve, _loadout.ActiveMagazineSize);
            UpdateStatus();
        }

        private int ResolveStatus()
        {
            if (ActiveReload.IsRunning)
            {
                return StatusReloading;
            }

            var isEmpty = _loadout.IsHeavyActive ? _loadout.IsEmpty : _pistol.IsOutOfAmmo;
            return isEmpty ? StatusEmpty : StatusNone;
        }

        private void UpdateStatus()
        {
            var status = ResolveStatus();
            if (status == _status)
            {
                return;
            }

            _status = status;
            if (status == StatusReloading)
            {
                _view.SetStatus(ReloadingText, false);
                return;
            }

            _view.SetStatus(status == StatusEmpty ? NoAmmoText : string.Empty, status == StatusEmpty);
        }

        private void UpdateCharge()
        {
            var isShown = _heavy.IsChargeShown || _heavy.IsSpinningNow;
            if (isShown != _isChargeShown)
            {
                _isChargeShown = isShown;
                _view.ShowCharge(_isChargeShown);
            }

            if (_isChargeShown)
            {
                _view.SetCharge(_heavy.IsChargeShown ? _heavy.ChargeFraction : _heavy.SpinProgress);
            }
        }
    }
}

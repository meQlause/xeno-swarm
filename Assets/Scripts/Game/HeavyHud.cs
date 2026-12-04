using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public class HeavyHud
    {
        private const string ReloadingText = "RELOADING";
        private readonly HeavyHudView _view;
        private readonly WeaponLoadout _loadout;
        private readonly HeavyMount _mount;
        private bool _isReloadingShown;
        private bool _isChargeShown;

        public HeavyHud(HeavyHudView view, WeaponLoadout loadout, HeavyMount mount)
        {
            _view = view;
            _loadout = loadout;
            _mount = mount;
        }

        public void Bind()
        {
            _view.SwapPressed += () => _loadout.Toggle();
            _loadout.ActiveChanged += Refresh;
            _loadout.AmmoChanged += Refresh;
            Refresh();
        }

        public void Tick()
        {
            var isReloading = _mount.IsReloadingNow && _loadout.IsHeavyActive;
            if (isReloading != _isReloadingShown)
            {
                _isReloadingShown = isReloading;
                _view.SetStatus(isReloading ? ReloadingText : string.Empty);
            }

            if (_mount.IsChargeShown != _isChargeShown)
            {
                _isChargeShown = _mount.IsChargeShown;
                _view.ShowCharge(_isChargeShown);
            }

            if (_isChargeShown)
            {
                _view.SetCharge(_mount.ChargeFraction);
            }
        }

        private void Refresh()
        {
            _view.SetVisible(_loadout.HasHeavy);
            _view.SetAmmo(_loadout.Magazine, _loadout.Reserve);
        }
    }
}

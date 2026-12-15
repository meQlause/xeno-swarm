namespace ALS.Weapons
{
    public class HeavyAmmoLedger
    {
        private readonly WeaponLoadout _loadout;
        private float _reloadLeft;

        public HeavyAmmoLedger(WeaponLoadout loadout)
        {
            _loadout = loadout;
        }

        public WeaponLoadout Loadout => _loadout;

        public bool IsReloading => _reloadLeft > 0f;

        public bool TrySpend(int ammoPerShot, float reloadSeconds)
        {
            if (IsReloading || !_loadout.TryConsume(ammoPerShot))
            {
                return false;
            }

            if (_loadout.Magazine < ammoPerShot && _loadout.NeedsReload)
            {
                _reloadLeft = reloadSeconds;
            }

            return true;
        }

        public void Tick(float deltaTime)
        {
            if (!IsReloading)
            {
                return;
            }

            _reloadLeft -= deltaTime;
            if (_reloadLeft <= 0f)
            {
                _loadout.Reload();
            }
        }

        public void CancelReload() => _reloadLeft = 0f;
    }
}

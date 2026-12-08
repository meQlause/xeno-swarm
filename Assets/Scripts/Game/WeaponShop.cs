using ALS.Core;
using ALS.Progression;
using ALS.Weapons;

namespace ALS.Game
{
    public class WeaponShop
    {
        private readonly WeaponCatalog _catalog;
        private readonly StoryInventory _inventory;
        private readonly Wallet _wallet;
        private readonly WeaponLoadout _loadout;

        public WeaponShop(WeaponCatalog catalog, StoryInventory inventory, Wallet wallet, WeaponLoadout loadout)
        {
            _catalog = catalog;
            _inventory = inventory;
            _wallet = wallet;
            _loadout = loadout;
        }

        public bool IsAvailable(HeavyWeaponData data)
        {
            return data.IsListedInShop || _inventory.OwnsWeapon(data.WeaponId);
        }

        public int RefillCost()
        {
            return RefillCost(_loadout.HeavyId);
        }

        public int RefillCost(string weaponId)
        {
            if (weaponId == WeaponIds.Pistol)
            {
                var pistol = _loadout.Pistol;
                return AmmoPricing.RefillCost(
                    pistol.MissingRounds,
                    pistol.MagazineSize + pistol.MaxReserve,
                    _catalog.PistolRefillPrice
                );
            }

            if (string.IsNullOrEmpty(weaponId) || weaponId != _loadout.HeavyId)
            {
                return 0;
            }

            var data = _catalog.Find(weaponId);
            var total = _loadout.MagazineSize + _loadout.MaxReserve;
            return data == null ? 0 : AmmoPricing.RefillCost(_loadout.MissingRounds, total, data.RefillPrice);
        }

        public bool TryBuy(string weaponId)
        {
            var data = _catalog.Find(weaponId);
            if (data == null || !IsAvailable(data) || weaponId == _loadout.HeavyId)
            {
                return false;
            }

            if (!_wallet.TrySpend(Currency.Scrap, data.ScrapPrice))
            {
                return false;
            }

            _loadout.Equip(new HeavyStack(weaponId, data.MagazineSize, data.MaxReserve));
            return true;
        }

        public bool TryRefill()
        {
            return TryRefill(_loadout.HeavyId);
        }

        public bool TryRefill(string weaponId)
        {
            var cost = RefillCost(weaponId);
            if (cost <= 0 || !_wallet.TrySpend(Currency.Scrap, cost))
            {
                return false;
            }

            return weaponId == WeaponIds.Pistol ? _loadout.RefillPistol() : _loadout.Refill();
        }
    }
}

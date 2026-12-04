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
            var data = _catalog.Find(_loadout.HeavyId);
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
            var cost = RefillCost();
            return cost > 0 && _wallet.TrySpend(Currency.Scrap, cost) && _loadout.Refill();
        }
    }
}

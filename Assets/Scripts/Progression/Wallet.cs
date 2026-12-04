using System;
using ALS.Core;

namespace ALS.Progression
{
    public class Wallet
    {
        private readonly StoryInventory _inventory;

        public Wallet(StoryInventory inventory)
        {
            _inventory = inventory;
        }

        public event Action<Currency, int> Changed;

        public int Balance(Currency currency)
        {
            return currency == Currency.Scrap ? _inventory.Scrap : _inventory.Ember;
        }

        public void Add(Currency currency, int amount)
        {
            if (amount > 0)
            {
                Set(currency, Balance(currency) + amount);
            }
        }

        public bool CanAfford(Currency currency, int cost)
        {
            return Balance(currency) >= cost;
        }

        public bool TrySpend(Currency currency, int cost)
        {
            if (cost < 0 || !CanAfford(currency, cost))
            {
                return false;
            }

            Set(currency, Balance(currency) - cost);
            return true;
        }

        private void Set(Currency currency, int value)
        {
            if (currency == Currency.Scrap)
            {
                _inventory.Scrap = value;
            }
            else
            {
                _inventory.Ember = value;
            }

            Changed?.Invoke(currency, value);
        }
    }
}

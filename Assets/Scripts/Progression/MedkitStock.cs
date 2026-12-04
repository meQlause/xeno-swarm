using System;
using ALS.Core;

namespace ALS.Progression
{
    public class MedkitStock
    {
        private readonly StoryInventory _inventory;
        private readonly Wallet _wallet;

        public MedkitStock(StoryInventory inventory, Wallet wallet, int max, int price)
        {
            _inventory = inventory;
            _wallet = wallet;
            Max = max;
            Price = price;
        }

        public event Action Changed;

        public int Max { get; }

        public int Price { get; }

        public int Count => _inventory.Medkits;

        public bool IsFull => Count >= Max;

        public bool TryBuy()
        {
            if (IsFull || !_wallet.TrySpend(Currency.Scrap, Price))
            {
                return false;
            }

            Set(Count + 1);
            return true;
        }

        public bool TryUse()
        {
            if (Count <= 0)
            {
                return false;
            }

            Set(Count - 1);
            return true;
        }

        public void Restore(int count)
        {
            Set(Math.Clamp(count, 0, Max));
        }

        private void Set(int count)
        {
            _inventory.Medkits = count;
            Changed?.Invoke();
        }
    }
}

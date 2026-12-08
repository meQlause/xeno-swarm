using System;
using ALS.Core;
using ALS.Progression;
using ALS.UI;

namespace ALS.Game
{
    public class ItemCollector
    {
        private readonly BuffKit _buffs;
        private readonly StoryInventory _inventory;
        private readonly Wallet _wallet;
        private readonly LootTuning _tuning;
        private readonly BannerView _banner;

        public ItemCollector(BuffKit buffs, StoryLedgers ledgers, LootTuning tuning, BannerView banner)
        {
            _buffs = buffs;
            _inventory = ledgers.Inventory;
            _wallet = ledgers.Wallet;
            _tuning = tuning;
            _banner = banner;
        }

        public void Collect(ItemDrop drop)
        {
            if (_buffs.TryCollect(drop.Kind))
            {
                _banner.Show(drop.Kind.ToString().ToUpperInvariant());
            }
            else if (drop.Kind == ItemKind.Grenade)
            {
                _inventory.Grenades = Math.Min(_tuning.GrenadeMax, _inventory.Grenades + drop.Amount);
            }
            else if (drop.Kind == ItemKind.Lore)
            {
                CollectLore(drop.LoreId);
            }
        }

        private void CollectLore(string loreId)
        {
            if (_inventory.AddLore(loreId))
            {
                _banner.Show("LOG FOUND");
            }
            else
            {
                _wallet.Add(Currency.Scrap, _tuning.RepeatLoreScrap);
            }
        }
    }
}

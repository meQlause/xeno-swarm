using ALS.Core;
using ALS.Enemies;
using ALS.Progression;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class StoryPickups
    {
        private const string KeyPrefix = "pickup:";
        private const string FirstEmber = "first:Ember";
        private readonly StoryDefinitions _defs;
        private readonly Wallet _wallet;
        private readonly IRandomSource _random;
        private readonly PickupField _scrap;
        private readonly PickupField _ember;

        public StoryPickups(StoryDefinitions defs, Wallet wallet, IRandomSource random, PickupField[] fields)
        {
            _defs = defs;
            _wallet = wallet;
            _random = random;
            _scrap = fields[0];
            _ember = fields[1];
        }

        public void BindHud(StoryHudView hud)
        {
            hud.SetScrap(_wallet.Balance(Currency.Scrap));
            hud.SetEmber(_wallet.Balance(Currency.Ember));
            _wallet.Changed += (currency, value) =>
            {
                if (currency == Currency.Scrap)
                {
                    hud.SetScrap(value);
                }
                else
                {
                    hud.SetEmber(value);
                }
            };
        }

        public void BindDrops(BurrowSpawner burrows, BossSpawner bosses)
        {
            burrows.CrawlerDied += DropScrap;
            bosses.Died += (position, _) => _ember.Drop(position, _defs.Economy.BossEmberDrop);
        }

        public void BindPlaced(PlacedPickup[] placed, ChapterDirector chapter, Transform player, StatModifiers stats)
        {
            _ember.Collected += (_, _) => chapter.Recall(FirstEmber);
            foreach (var pickup in placed)
            {
                var key = KeyPrefix + pickup.PickupId;
                if (chapter.Progress.IsCompleted(key))
                {
                    pickup.gameObject.SetActive(false);
                    continue;
                }

                pickup.Bind(_wallet, stats, player);
                pickup.Collected += found => Remember(chapter, key, found.Currency);
            }
        }

        private static void Remember(ChapterDirector chapter, string key, Currency currency)
        {
            if (currency == Currency.Ember)
            {
                chapter.Recall(FirstEmber);
            }

            chapter.Recall(key);
            chapter.Progress.Complete(key);
        }

        private void DropScrap(Vector3 position)
        {
            var economy = _defs.Economy;
            var amount = PickupRules.RollScrapDrop(
                _random,
                economy.ScrapDropChance,
                economy.ScrapDropMinimum,
                economy.ScrapDropMaximum
            );
            if (amount > 0)
            {
                _scrap.Drop(position, amount);
            }
        }
    }
}

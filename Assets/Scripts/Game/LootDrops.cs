using System;
using ALS.Map;
using UnityEngine;

namespace ALS.Game
{
    public class LootDrops
    {
        private readonly LootFields _fields;
        private readonly Action<Vector3> _dropAmmo;
        private readonly Action<Vector3> _spawnCrawler;

        public LootDrops(LootFields fields, Action<Vector3> dropAmmo, Action<Vector3> spawnCrawler)
        {
            _fields = fields;
            _dropAmmo = dropAmmo;
            _spawnCrawler = spawnCrawler;
        }

        public void Drop(Vector3 position, LootDrop loot)
        {
            if (loot.Scrap > 0)
            {
                _fields.Scrap.Drop(position, loot.Scrap);
            }

            if (loot.Ember > 0)
            {
                _fields.Ember.Drop(position, loot.Ember);
            }

            if (loot.HasMedkit)
            {
                _fields.Heal.Drop(position);
            }

            if (loot.HasAmmo)
            {
                _dropAmmo(position);
            }

            if (!loot.Item.IsNone)
            {
                _fields.Items.Drop(position, loot.Item);
            }

            for (var index = 0; index < loot.TrapCrawlers; index++)
            {
                _spawnCrawler(position);
            }
        }
    }
}

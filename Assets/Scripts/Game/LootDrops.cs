using ALS.Map;
using ALS.Progression;
using UnityEngine;

namespace ALS.Game
{
    public class LootDrops
    {
        private readonly PickupField _scrap;
        private readonly HealPickupField _heal;

        public LootDrops(PickupField scrap, HealPickupField heal)
        {
            _scrap = scrap;
            _heal = heal;
        }

        public void Drop(Vector3 position, LootDrop loot)
        {
            if (loot.Scrap > 0)
            {
                _scrap.Drop(position, loot.Scrap);
            }

            if (loot.HasMedkit)
            {
                _heal.Drop(position);
            }
        }
    }
}

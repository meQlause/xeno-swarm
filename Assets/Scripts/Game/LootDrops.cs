using System;
using ALS.Map;
using ALS.Progression;
using UnityEngine;

namespace ALS.Game
{
    public class LootDrops
    {
        private readonly PickupField _scrap;
        private readonly HealPickupField _heal;
        private readonly Action<Vector3> _dropAmmo;

        public LootDrops(PickupField scrap, HealPickupField heal, Action<Vector3> dropAmmo)
        {
            _scrap = scrap;
            _heal = heal;
            _dropAmmo = dropAmmo;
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

            if (loot.HasAmmo)
            {
                _dropAmmo(position);
            }
        }
    }
}

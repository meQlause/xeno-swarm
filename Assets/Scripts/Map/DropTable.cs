using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    [CreateAssetMenu(menuName = "ALS/Drop Table", fileName = "DropTable")]
    public class DropTable : ScriptableObject
    {
        [SerializeField]
        private ScrapOption[] _scrap;

        [SerializeField]
        [Range(0f, 1f)]
        private float _medkitChance;

        [SerializeField]
        [Range(0f, 1f)]
        private float _ammoChance;

        [SerializeField]
        private ItemOption[] _items;

        [SerializeField]
        [Range(0f, 1f)]
        private float _itemChance;

        [SerializeField]
        [Range(0f, 1f)]
        private float _emberChance;

        [SerializeField]
        [Min(0)]
        private int _emberAmount;

        [SerializeField]
        [Min(0)]
        private int _trapMin;

        [SerializeField]
        [Min(0)]
        private int _trapMax;

        public LootDrop Roll(IRandomSource random)
        {
            var loot = LootRoller.Roll(random, _scrap, _medkitChance, _ammoChance);
            var item = LootRoller.RollItem(random, _items, _itemChance);
            var ember = LootRoller.RollEmber(random, _emberChance, _emberAmount);
            var crawlers = _trapMax > 0 ? LootRoller.Between(random, _trapMin, _trapMax) : 0;
            return loot.WithExtras(item, ember, crawlers);
        }
    }
}

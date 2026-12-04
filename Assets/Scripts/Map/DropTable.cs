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

        public LootDrop Roll(IRandomSource random)
        {
            return LootRoller.Roll(random, _scrap, _medkitChance, _ammoChance);
        }
    }
}

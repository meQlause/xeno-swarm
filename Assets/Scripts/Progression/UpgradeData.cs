using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Upgrade", fileName = "Upgrade")]
    public class UpgradeData : ScriptableObject
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _title;

        [SerializeField]
        private string _description;

        [SerializeField]
        private Sprite _icon;

        [SerializeField]
        private Rarity _rarity;

        [SerializeField]
        private int _maxStacks = 1;

        [SerializeField]
        private UpgradeEffect _effect;

        [SerializeField]
        private float _amount;

        public string UpgradeId => _id;

        public string Title => _title;

        public string Description => _description;

        public Sprite Icon => _icon;

        public Rarity Rarity => _rarity;

        public UpgradeEffect Effect => _effect;

        public float Amount => _amount;

        public UpgradeDefinition ToDefinition()
        {
            return new UpgradeDefinition(_id, _rarity, _maxStacks);
        }
    }
}

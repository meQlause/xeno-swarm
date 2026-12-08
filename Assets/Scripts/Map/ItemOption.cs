using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    [Serializable]
    public struct ItemOption
    {
        [SerializeField]
        private ItemKind _kind;

        [SerializeField]
        [Min(1)]
        private int _minAmount;

        [SerializeField]
        [Min(1)]
        private int _maxAmount;

        [SerializeField]
        private string _loreId;

        [SerializeField]
        [Min(0f)]
        private float _weight;

        public ItemOption(ItemKind kind, int amount, float weight)
        {
            _kind = kind;
            _minAmount = amount;
            _maxAmount = amount;
            _loreId = string.Empty;
            _weight = weight;
        }

        public ItemKind Kind => _kind;

        public int MinAmount => _minAmount;

        public int MaxAmount => _maxAmount;

        public string LoreId => _loreId;

        public float Weight => _weight;
    }
}

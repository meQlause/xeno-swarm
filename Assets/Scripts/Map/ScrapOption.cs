using System;
using UnityEngine;

namespace ALS.Map
{
    [Serializable]
    public struct ScrapOption
    {
        [SerializeField]
        [Min(0)]
        private int _amount;

        [SerializeField]
        [Min(0f)]
        private float _weight;

        public ScrapOption(int amount, float weight)
        {
            _amount = amount;
            _weight = weight;
        }

        public int Amount => _amount;

        public float Weight => _weight;
    }
}

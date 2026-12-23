using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class BossWeakSpotData
    {
        [SerializeField]
        private float _closedScale = 1f;

        [SerializeField]
        private float _openScale = 2f;

        [SerializeField]
        private float _breatheInterval;

        [SerializeField]
        private float _breatheSeconds = 3f;

        [SerializeField]
        private bool _hasArmor;

        [SerializeField]
        private int _armorBreaksAtPhase = 1;

        [SerializeField]
        private ArmorTuning _armor = new ArmorTuning();

        public float ClosedScale => _closedScale;

        public float OpenScale => _openScale;

        public float BreatheInterval => _breatheInterval;

        public float BreatheSeconds => _breatheSeconds;

        public bool HasArmor => _hasArmor;

        public int ArmorBreaksAtPhase => _armorBreaksAtPhase;

        public ArmorTuning Armor => _armor;
    }
}

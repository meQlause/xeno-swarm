using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    [Serializable]
    public struct SkillEffectEntry
    {
        [SerializeField]
        private UpgradeEffect _effect;

        [SerializeField]
        private float _amount;

        public UpgradeEffect Effect => _effect;

        public float Amount => _amount;
    }
}

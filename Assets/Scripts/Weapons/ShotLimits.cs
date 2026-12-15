using UnityEngine;

namespace ALS.Weapons
{
    public class ShotLimits : ScriptableObject
    {
        [SerializeField]
        [Min(0.5f)]
        private float _maxOriginDistance = 3f;

        [SerializeField]
        [Min(1f)]
        private float _burstShots = 3f;

        [SerializeField]
        [Min(1f)]
        private float _rateTolerance = 1.25f;

        [SerializeField]
        [Min(1)]
        private int _teammateEffectPoolSize = 8;

        [SerializeField]
        [Min(1f)]
        private float _meleeBurstStrikes = 1f;

        public float MeleeBurstStrikes => _meleeBurstStrikes;

        public int TeammateEffectPoolSize => _teammateEffectPoolSize;

        public float MaxOriginDistance => _maxOriginDistance;

        public float BurstShots => _burstShots;

        public float RateTolerance => _rateTolerance;
    }
}

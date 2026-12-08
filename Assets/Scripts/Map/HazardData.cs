using UnityEngine;

namespace ALS.Map
{
    [CreateAssetMenu(menuName = "ALS/Hazard", fileName = "Hazard")]
    public class HazardData : ScriptableObject
    {
        [SerializeField]
        [Min(1)]
        private int _health = 20;

        [SerializeField]
        private float _radius = 3f;

        [SerializeField]
        private int _damage = 30;

        [SerializeField]
        private float _seconds = 4f;

        [SerializeField]
        private float _tickSeconds = 0.25f;

        [SerializeField]
        private float _slowScale = 1f;

        [SerializeField]
        private int _chainTargets = 3;

        [SerializeField]
        private float _chainRange = 6f;

        [SerializeField]
        private float _waterMultiplier = 1.5f;

        [SerializeField]
        private float _healFraction = 0.2f;

        [SerializeField]
        private int _shards = 6;

        [SerializeField]
        private float _coneHalfAngle = 35f;

        [SerializeField]
        private int _capacity = 48;

        [SerializeField]
        private int _scrapCost = 40;

        [SerializeField]
        private int _hitsRequired = 3;

        [SerializeField]
        private LayerMask _enemyMask;

        [SerializeField]
        private LayerMask _waterMask;

        public int Health => _health;

        public float Radius => _radius;

        public int Damage => _damage;

        public float Seconds => _seconds;

        public float TickSeconds => _tickSeconds;

        public float SlowScale => _slowScale;

        public ChainSpec Chain => new ChainSpec(_chainTargets, _chainRange);

        public float WaterMultiplier => _waterMultiplier;

        public float HealFraction => _healFraction;

        public int Shards => _shards;

        public HazardCone Cone => new HazardCone(_coneHalfAngle, _radius);

        public int Capacity => _capacity;

        public int ScrapCost => _scrapCost;

        public int HitsRequired => _hitsRequired;

        public LayerMask EnemyMask => _enemyMask;

        public LayerMask WaterMask => _waterMask;
    }
}

using UnityEngine;

namespace ALS.Weapons
{
    public class WeaponData : ScriptableObject
    {
        [SerializeField]
        private int _damage = 10;

        [SerializeField]
        private float _fireRate = 8f;

        [SerializeField]
        private float _boltSpeed = 40f;

        [SerializeField]
        private float _range = 18f;

        [SerializeField]
        private float _spreadDegrees = 2f;

        [SerializeField]
        private float _critChance = 0.1f;

        [SerializeField]
        private float _critMultiplier = 2f;

        [SerializeField]
        private float _boltRadius = 0.1f;

        [SerializeField]
        private float _boltHeight = 0.4f;

        [SerializeField]
        private int _poolSize = 32;

        [SerializeField]
        private LayerMask _hitMask;

        public int Damage => _damage;

        public float FireRate => _fireRate;

        public float BoltSpeed => _boltSpeed;

        public float Range => _range;

        public float SpreadDegrees => _spreadDegrees;

        public float CritChance => _critChance;

        public float CritMultiplier => _critMultiplier;

        public float BoltRadius => _boltRadius;

        public float BoltHeight => _boltHeight;

        public int PoolSize => _poolSize;

        public LayerMask HitMask => _hitMask;
    }
}

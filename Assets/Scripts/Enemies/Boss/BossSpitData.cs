using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public class BossSpitData
    {
        [SerializeField]
        private float _seconds = 0.6f;

        [SerializeField]
        private int _count = 3;

        [SerializeField]
        private float _fanAngle = 20f;

        [SerializeField]
        private int _damage = 15;

        [SerializeField]
        private float _speed = 12f;

        [SerializeField]
        private float _range = 30f;

        [SerializeField]
        private float _hitRadius = 0.8f;

        [SerializeField]
        private int _poolSize = 9;

        [SerializeField]
        private LayerMask _obstacleMask;

        [SerializeField]
        private AcidGlob _projectile;

        public float Seconds => _seconds;

        public int Count => _count;

        public float FanAngle => _fanAngle;

        public int Damage => _damage;

        public float Speed => _speed;

        public float Range => _range;

        public float HitRadius => _hitRadius;

        public int PoolSize => _poolSize;

        public LayerMask ObstacleMask => _obstacleMask;

        public AcidGlob Projectile => _projectile;

        internal static BossSpitData ForSpitter() =>
            new BossSpitData
            {
                _count = 1,
                _damage = 9,
                _speed = 15f,
                _range = 21f,
                _poolSize = 24,
                _obstacleMask = 1 << LayerMask.NameToLayer("Props"),
            };
    }
}

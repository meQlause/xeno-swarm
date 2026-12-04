using UnityEngine;

namespace ALS.Map
{
    public class PropData : ScriptableObject
    {
        [SerializeField]
        private int _health = 30;

        [SerializeField]
        private float _damagedFraction = 0.5f;

        [SerializeField]
        private float _blastRadius = 4f;

        [SerializeField]
        private int _enemyDamage = 60;

        [SerializeField]
        private int _playerDamage = 20;

        [SerializeField]
        private float _chainDelaySeconds = 0.1f;

        [SerializeField]
        private int _blastCapacity = 64;

        [SerializeField]
        private LayerMask _enemyMask;

        [SerializeField]
        private LayerMask _propMask;

        [SerializeField]
        private int _orbCount = 3;

        [SerializeField]
        private LayerMask _breakableMask;

        public int Health => _health;

        public float DamagedFraction => _damagedFraction;

        public float BlastRadius => _blastRadius;

        public int EnemyDamage => _enemyDamage;

        public int PlayerDamage => _playerDamage;

        public float ChainDelaySeconds => _chainDelaySeconds;

        public int BlastCapacity => _blastCapacity;

        public LayerMask EnemyMask => _enemyMask;

        public LayerMask PropMask => _propMask;

        public int OrbCount => _orbCount;

        public LayerMask BreakableMask => _breakableMask;
    }
}

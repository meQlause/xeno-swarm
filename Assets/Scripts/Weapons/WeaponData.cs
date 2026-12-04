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
        private LayerMask _groundMask;

        [SerializeField]
        private float _groundProbeRise = 3f;

        [SerializeField]
        private float _groundProbeRange = 40f;

        [SerializeField]
        private int _poolSize = 32;

        [SerializeField]
        private LayerMask _blockMask;

        [SerializeField]
        private LayerMask _enemyMask;

        [SerializeField]
        private float _enemyReach = 40f;

        [SerializeField]
        private float _probeAhead = 2.5f;

        [SerializeField]
        private float _maxSlope = 0.7f;

        [SerializeField]
        private float _multiBoltSpreadDegrees = 10f;

        [SerializeField]
        private float _blastRadius = 1.5f;

        [SerializeField]
        private float _blastDamageFraction = 0.4f;

        [SerializeField]
        private int _blastCapacity = 32;

        [SerializeField]
        private LayerMask _blastMask;

        [SerializeField]
        private float _staggerDistance = 1.2f;

        [SerializeField]
        private float _staggerSlowScale = 0.5f;

        [SerializeField]
        private float _staggerSeconds = 1.5f;

        [SerializeField]
        private bool _alwaysStagger;

        [SerializeField]
        private int _basePierce;

        [SerializeField]
        private bool _piercesEnemiesOnly;

        [SerializeField]
        [Range(0.001f, 1f)]
        private float _heatPerShot = 0.045f;

        [SerializeField]
        private float _coolDelay = 0.25f;

        [SerializeField]
        private float _coolRate = 0.6f;

        [SerializeField]
        private float _overheatLockSeconds = 1.5f;

        public int Damage => _damage;

        public float FireRate => _fireRate;

        public float BoltSpeed => _boltSpeed;

        public float Range => _range;

        public float SpreadDegrees => _spreadDegrees;

        public float CritChance => _critChance;

        public float CritMultiplier => _critMultiplier;

        public float BoltRadius => _boltRadius;

        public float BoltHeight => _boltHeight;

        public LayerMask GroundMask => _groundMask;

        public float GroundProbeRise => _groundProbeRise;

        public float GroundProbeRange => _groundProbeRange;

        public int PoolSize => _poolSize;

        public LayerMask BlockMask => _blockMask;

        public LayerMask EnemyMask => _enemyMask;

        public float EnemyReach => _enemyReach;

        public float ProbeAhead => _probeAhead;

        public float MaxSlope => _maxSlope;

        public float MultiBoltSpreadDegrees => _multiBoltSpreadDegrees;

        public float BlastRadius => _blastRadius;

        public float BlastDamageFraction => _blastDamageFraction;

        public int BlastCapacity => _blastCapacity;

        public LayerMask BlastMask => _blastMask;

        public float StaggerDistance => _staggerDistance;

        public float StaggerSlowScale => _staggerSlowScale;

        public float StaggerSeconds => _staggerSeconds;

        public bool AlwaysStagger => _alwaysStagger;

        public int BasePierce => _basePierce;

        public bool PiercesEnemiesOnly => _piercesEnemiesOnly;

        public float HeatPerShot => _heatPerShot;

        public float CoolDelay => _coolDelay;

        public float CoolRate => _coolRate;

        public float OverheatLockSeconds => _overheatLockSeconds;
    }
}

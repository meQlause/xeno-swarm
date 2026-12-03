using UnityEngine;

namespace ALS.Enemies
{
    public class EnemyData : ScriptableObject
    {
        [SerializeField]
        private float _attackRange = 1.2f;

        [SerializeField]
        private float _windUpSeconds = 0.4f;

        [SerializeField]
        private int _damage = 10;

        [SerializeField]
        private float _cooldownSeconds = 1f;

        [SerializeField]
        private float _separationRadius = 0.8f;

        [SerializeField]
        private float _separationWeight = 4f;

        [SerializeField]
        private float _hitFlashSeconds = 0.06f;

        [SerializeField]
        private float _knockback = 0.5f;

        [SerializeField]
        private float _corpseSeconds = 3f;

        [SerializeField]
        private float _turnSpeed = 720f;

        [SerializeField]
        private float _groundHeight;

        [SerializeField]
        private int _neighbourCapacity = 16;

        [SerializeField]
        private int _effectPoolSize = 32;

        [SerializeField]
        private LayerMask _neighbourMask;

        [SerializeField]
        private LayerMask _obstacleMask;

        [SerializeField]
        private float _lookAhead = 1.5f;

        [SerializeField]
        private float _probeRadius = 0.4f;

        [SerializeField]
        private float _probeHeight = 0.4f;

        [SerializeField]
        private Color _flashColor = Color.white;

        public float AttackRange => _attackRange;

        public float WindUpSeconds => _windUpSeconds;

        public int Damage => _damage;

        public float CooldownSeconds => _cooldownSeconds;

        public float SeparationRadius => _separationRadius;

        public float SeparationWeight => _separationWeight;

        public float HitFlashSeconds => _hitFlashSeconds;

        public float Knockback => _knockback;

        public float CorpseSeconds => _corpseSeconds;

        public float TurnSpeed => _turnSpeed;

        public float GroundHeight => _groundHeight;

        public int NeighbourCapacity => _neighbourCapacity;

        public int EffectPoolSize => _effectPoolSize;

        public LayerMask NeighbourMask => _neighbourMask;

        public Color FlashColor => _flashColor;

        public LayerMask ObstacleMask => _obstacleMask;

        public float LookAhead => _lookAhead;

        public float ProbeRadius => _probeRadius;

        public float ProbeHeight => _probeHeight;
    }
}

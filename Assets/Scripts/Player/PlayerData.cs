using UnityEngine;

namespace ALS.Player
{
    public class PlayerData : ScriptableObject
    {
        [SerializeField]
        private int _maxHealth = 100;

        [SerializeField]
        private float _maxSpeed = 6f;

        [SerializeField]
        private float _acceleration = 40f;

        [SerializeField]
        private float _deceleration = 50f;

        [SerializeField]
        private float _moveDeadZone = 0.15f;

        [SerializeField]
        private float _aimThreshold = 0.35f;

        [SerializeField]
        private float _turnSpeed = 900f;

        [SerializeField]
        private float _idleSpeed = 0.1f;

        [SerializeField]
        private float _viewYaw = 45f;

        [SerializeField]
        private float _assistAngle = 12f;

        [SerializeField]
        private float _assistRange = 14f;

        [SerializeField]
        private int _assistCandidates = 128;

        [SerializeField]
        private float _blendDamping = 0.08f;

        [SerializeField]
        private Vector2 _arenaCenter = Vector2.zero;

        [SerializeField]
        private float _arenaRadius = 16.5f;

        [SerializeField]
        private float _landingPushOut = 0.6f;

        [SerializeField]
        private float _buriedPushSpeed = 8f;

        public int MaxHealth => _maxHealth;

        public float MaxSpeed => _maxSpeed;

        public float Acceleration => _acceleration;

        public float Deceleration => _deceleration;

        public float MoveDeadZone => _moveDeadZone;

        public float AimThreshold => _aimThreshold;

        public float TurnSpeed => _turnSpeed;

        public float IdleSpeed => _idleSpeed;

        public float ViewYaw => _viewYaw;

        public float AssistAngle => _assistAngle;

        public float AssistRange => _assistRange;

        public int AssistCandidates => _assistCandidates;

        public float BlendDamping => _blendDamping;

        public Vector2 ArenaCenter => _arenaCenter;

        public float ArenaRadius => _arenaRadius;

        public float LandingPushOut => _landingPushOut;

        public float BuriedPushSpeed => _buriedPushSpeed;
    }
}

using UnityEngine;

namespace ALS.Enemies
{
    public class GhostSettings : ScriptableObject
    {
        [SerializeField]
        [Min(1f)]
        private float _followRate = 18f;

        [SerializeField]
        [Min(0.5f)]
        private float _teleportDistance = 6f;

        [SerializeField]
        [Min(0.05f)]
        private float _staleSeconds = 0.5f;

        [SerializeField]
        [Min(1)]
        private int _poolSize = 160;

        [SerializeField]
        [Min(0f)]
        private float _hitNumberHeight = 1.2f;

        public float FollowRate => _followRate;

        public float TeleportDistance => _teleportDistance;

        public float StaleSeconds => _staleSeconds;

        public int PoolSize => _poolSize;

        public float HitNumberHeight => _hitNumberHeight;
    }
}

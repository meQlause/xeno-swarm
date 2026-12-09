using UnityEngine;

namespace ALS.Feedback
{
    [CreateAssetMenu(menuName = "ALS/Feedback Data", fileName = "Feedback")]
    public class FeedbackData : ScriptableObject
    {
        [SerializeField]
        private float _hitstopScale;

        [SerializeField]
        private float _playerHurtHitstop = 0.04f;

        [SerializeField]
        private float _barrelHitstop = 0.06f;

        [SerializeField]
        private float _bossDeathHitstop = 0.12f;

        [SerializeField]
        private float _shotImpulse = 0.03f;

        [SerializeField]
        private float _playerHurtImpulse = 0.15f;

        [SerializeField]
        private float _explosionImpulse = 0.4f;

        [SerializeField]
        private float _stompImpulse = 0.8f;

        [SerializeField]
        private float _roarImpulse = 0.6f;

        [SerializeField]
        private float _shakeSeconds = 0.35f;

        [SerializeField]
        private float _landImpulse = 0.25f;

        [SerializeField]
        private float _bossStepImpulse = 0.12f;

        [SerializeField]
        private int _dustPoolSize = 4;

        [SerializeField]
        private GameObject _scorchDecalPrefab;

        [SerializeField]
        private GameObject _frostDecalPrefab;

        [SerializeField]
        private GameObject _acidPuddlePrefab;

        [SerializeField]
        private GameObject _ashHuskPrefab;

        [SerializeField]
        private GameObject _iceShardsPrefab;

        public float HitstopScale => _hitstopScale;

        public float PlayerHurtHitstop => _playerHurtHitstop;

        public float BarrelHitstop => _barrelHitstop;

        public float BossDeathHitstop => _bossDeathHitstop;

        public float ShotImpulse => _shotImpulse;

        public float PlayerHurtImpulse => _playerHurtImpulse;

        public float ExplosionImpulse => _explosionImpulse;

        public float StompImpulse => _stompImpulse;

        public float RoarImpulse => _roarImpulse;

        public float ShakeSeconds => _shakeSeconds;

        public float LandImpulse => _landImpulse;

        public float BossStepImpulse => _bossStepImpulse;

        public int DustPoolSize => _dustPoolSize;

        public GameObject ScorchDecalPrefab => _scorchDecalPrefab;

        public GameObject FrostDecalPrefab => _frostDecalPrefab;

        public GameObject AcidPuddlePrefab => _acidPuddlePrefab;

        public GameObject AshHuskPrefab => _ashHuskPrefab;

        public GameObject IceShardsPrefab => _iceShardsPrefab;
    }
}

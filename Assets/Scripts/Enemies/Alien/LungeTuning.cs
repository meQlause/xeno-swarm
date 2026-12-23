using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class LungeTuning
    {
        [SerializeField]
        private float _prowlSeconds = 2.5f;

        [SerializeField]
        private float _range = 8f;

        [SerializeField]
        private float _windUpSeconds = 0.5f;

        [SerializeField]
        private float _distance = 9f;

        [SerializeField]
        private float _speed = 14f;

        [SerializeField]
        private float _hitRadius = 1.2f;

        [SerializeField]
        private float _recoverSeconds = 0.9f;

        public float ProwlSeconds => _prowlSeconds;

        public float Range => _range;

        public float WindUpSeconds => _windUpSeconds;

        public float Distance => _distance;

        public float Speed => _speed;

        public float HitRadius => _hitRadius;

        public float RecoverSeconds => _recoverSeconds;
    }
}

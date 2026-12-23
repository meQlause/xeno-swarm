using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class HearingTuning
    {
        [SerializeField]
        private float _quietSpeed = 2.6f;

        [SerializeField]
        private float _quietRadius = 2f;

        [SerializeField]
        private float _stepRadius = 10f;

        [SerializeField]
        private float _shotRadius = 30f;

        [SerializeField]
        private float _heavyShotRadius = 38f;

        [SerializeField]
        private float _hitRadius = 16f;

        [SerializeField]
        private float _shriekRadius = 25f;

        [SerializeField]
        private float _touchDistance = 3f;

        [SerializeField]
        private float _alertSeconds = 1f;

        [SerializeField]
        private float _investigateSeconds = 6f;

        [SerializeField]
        private float _silenceSeconds = 5f;

        [SerializeField]
        private float _searchSeconds = 8f;

        [SerializeField]
        private float _patrolScale = 0.74f;

        [SerializeField]
        private float _investigateScale = 1.3f;

        [SerializeField]
        private float _huntScale = 1.77f;

        [SerializeField]
        private float _patrolRadius = 8f;

        [SerializeField]
        private float _patrolPauseSeconds = 3f;

        public float QuietSpeed => _quietSpeed;

        public float QuietRadius => _quietRadius;

        public float StepRadius => _stepRadius;

        public float ShotRadius => _shotRadius;

        public float HeavyShotRadius => _heavyShotRadius;

        public float HitRadius => _hitRadius;

        public float ShriekRadius => _shriekRadius;

        public float TouchDistance => _touchDistance;

        public float AlertSeconds => _alertSeconds;

        public float InvestigateSeconds => _investigateSeconds;

        public float SilenceSeconds => _silenceSeconds;

        public float SearchSeconds => _searchSeconds;

        public float PatrolScale => _patrolScale;

        public float InvestigateScale => _investigateScale;

        public float HuntScale => _huntScale;

        public float PatrolRadius => _patrolRadius;

        public float PatrolPauseSeconds => _patrolPauseSeconds;
    }
}

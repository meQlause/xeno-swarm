using System;
using UnityEngine;

namespace ALS.Game
{
    [Serializable]
    public sealed class PursuitTuning
    {
        [SerializeField]
        private float _startGap = 55f;

        [SerializeField]
        private float _baseSpeed = 5.5f;

        [SerializeField]
        private float _provokedSpeed = 7.5f;

        [SerializeField]
        private float _provokedSeconds = 2f;

        [SerializeField]
        private float _farGap = 85f;

        [SerializeField]
        private float _farSpeed = 6.2f;

        [SerializeField]
        private int _assistAfterFails = 3;

        [SerializeField]
        private float _assistScale = 0.9f;

        [SerializeField]
        private float _lungeGap = 12f;

        [SerializeField]
        private float _lungeTellSeconds = 0.6f;

        [SerializeField]
        private float _lungeCooldownSeconds = 15f;

        [SerializeField]
        private float _lungeResetGap = 20f;

        [SerializeField]
        private float _lungeRadius = 4.5f;

        [SerializeField]
        private float _biteDistance = 6f;

        [SerializeField]
        private float _biteCooldownSeconds = 1.5f;

        [SerializeField]
        private int _damage = 24;

        public float StartGap => _startGap;

        public float BaseSpeed => _baseSpeed;

        public float ProvokedSpeed => _provokedSpeed;

        public float ProvokedSeconds => _provokedSeconds;

        public float FarGap => _farGap;

        public float FarSpeed => _farSpeed;

        public int AssistAfterFails => _assistAfterFails;

        public float AssistScale => _assistScale;

        public float LungeGap => _lungeGap;

        public float LungeTellSeconds => _lungeTellSeconds;

        public float LungeCooldownSeconds => _lungeCooldownSeconds;

        public float LungeResetGap => _lungeResetGap;

        public float LungeRadius => _lungeRadius;

        public float BiteDistance => _biteDistance;

        public float BiteCooldownSeconds => _biteCooldownSeconds;

        public int Damage => _damage;
    }
}

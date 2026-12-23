using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class StandoffTuning
    {
        [SerializeField]
        private float _retreatDistance = 5f;

        [SerializeField]
        private float _safeDistance = 8f;

        [SerializeField]
        private float _retreatSeconds = 1.6f;

        [SerializeField]
        private float _standSeconds = 2f;

        [SerializeField]
        private float _speedScale = 1.3f;

        public float RetreatDistance => _retreatDistance;

        public float SafeDistance => _safeDistance;

        public float RetreatSeconds => _retreatSeconds;

        public float StandSeconds => _standSeconds;

        public float SpeedScale => _speedScale;
    }
}

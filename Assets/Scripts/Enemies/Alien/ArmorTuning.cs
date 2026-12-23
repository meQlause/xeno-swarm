using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class ArmorTuning
    {
        [SerializeField]
        private float _frontHalfAngle = 70f;

        [SerializeField]
        private float _frontScale = 0.15f;

        [SerializeField]
        private float _backHalfAngle = 60f;

        [SerializeField]
        private float _backScale = 2f;

        [SerializeField]
        private float _turnScale = 0.3f;

        public float FrontHalfAngle => _frontHalfAngle;

        public float FrontScale => _frontScale;

        public float BackHalfAngle => _backHalfAngle;

        public float BackScale => _backScale;

        public float TurnScale => _turnScale;
    }
}

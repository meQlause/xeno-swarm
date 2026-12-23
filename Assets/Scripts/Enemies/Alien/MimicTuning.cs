using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class MimicTuning
    {
        [SerializeField]
        private LungeTuning _lunge = new LungeTuning();

        [SerializeField]
        private float _revealDistance = 10f;

        [SerializeField]
        private float _patienceSeconds = 12f;

        [SerializeField]
        private float _transformSeconds = 1f;

        [SerializeField]
        private float _weakScale = 2.5f;

        public LungeTuning Lunge => _lunge;

        public float RevealDistance => _revealDistance;

        public float PatienceSeconds => _patienceSeconds;

        public float TransformSeconds => _transformSeconds;

        public float WeakScale => _weakScale;
    }
}

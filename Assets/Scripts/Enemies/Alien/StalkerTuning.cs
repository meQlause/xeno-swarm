using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class StalkerTuning
    {
        [SerializeField]
        private LungeTuning _lunge = new LungeTuning();

        [SerializeField]
        private float _orbitRadius = 6f;

        [SerializeField]
        private float _revealSeconds = 0.4f;

        [SerializeField]
        private Material _cloak;

        public LungeTuning Lunge => _lunge;

        public float OrbitRadius => _orbitRadius;

        public float RevealSeconds => _revealSeconds;

        public Material Cloak => _cloak;
    }
}

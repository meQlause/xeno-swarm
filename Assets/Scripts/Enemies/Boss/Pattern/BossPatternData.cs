using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class BossPatternData
    {
        [SerializeField]
        private BossMove[] _moves = Array.Empty<BossMove>();

        [SerializeField]
        private float _openingSeconds = 1.5f;

        [SerializeField]
        private float _interval = 1.2f;

        [SerializeField]
        private float[] _phaseShares = Array.Empty<float>();

        [SerializeField]
        private BossAttack _phaseAttack = BossAttack.Roar;

        [SerializeField]
        private float _phaseSeconds = 1.5f;

        [SerializeField]
        private float _phaseExposeSeconds;

        [SerializeField]
        private float _phaseSpeedGain;

        [SerializeField]
        private float _markerRadius = 3.5f;

        [SerializeField]
        private BossWeakSpotData _weakSpot = new BossWeakSpotData();

        [SerializeField]
        private Material _warning;

        [SerializeField]
        private Material _exposed;

        public BossMove[] Moves => _moves;

        public float OpeningSeconds => _openingSeconds;

        public float Interval => _interval;

        public float[] PhaseShares => _phaseShares;

        public BossAttack PhaseAttack => _phaseAttack;

        public float PhaseSeconds => _phaseSeconds;

        public float PhaseExposeSeconds => _phaseExposeSeconds;

        public float PhaseSpeedGain => _phaseSpeedGain;

        public float MarkerRadius => _markerRadius;

        public BossWeakSpotData WeakSpot => _weakSpot;

        public Material Warning => _warning;

        public Material Exposed => _exposed;
    }
}

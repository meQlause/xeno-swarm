using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class BurrowTuning
    {
        [SerializeField]
        private float _minTunnelSeconds = 1.2f;

        [SerializeField]
        private float _maxTunnelSeconds = 8f;

        [SerializeField]
        private float _tunnelSpeedScale = 1.3f;

        [SerializeField]
        private float _eruptRange = 1.5f;

        [SerializeField]
        private float _tellSeconds = 1.5f;

        [SerializeField]
        private float _eruptRadius = 2.2f;

        [SerializeField]
        private float _surfacedSeconds = 4f;

        [SerializeField]
        private float _diveSeconds = 0.6f;

        [SerializeField]
        private float _depth = 2.2f;

        [SerializeField]
        private float _sinkSpeed = 6f;

        public float MinTunnelSeconds => _minTunnelSeconds;

        public float MaxTunnelSeconds => _maxTunnelSeconds;

        public float TunnelSpeedScale => _tunnelSpeedScale;

        public float EruptRange => _eruptRange;

        public float TellSeconds => _tellSeconds;

        public float EruptRadius => _eruptRadius;

        public float SurfacedSeconds => _surfacedSeconds;

        public float DiveSeconds => _diveSeconds;

        public float Depth => _depth;

        public float SinkSpeed => _sinkSpeed;
    }
}

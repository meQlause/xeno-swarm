using UnityEngine;

namespace ALS.Navigation
{
    public class NavSettings : ScriptableObject
    {
        [SerializeField]
        private float _cellSize = 0.5f;

        [SerializeField]
        private float _halfExtent = 18.5f;

        [SerializeField]
        private LayerMask _obstacleMask;

        [SerializeField]
        private LayerMask _groundMask;

        [SerializeField]
        private float _groundProbeTop = 45f;

        [SerializeField]
        private float _groundProbeRange = 70f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _minGroundNormal = 0.7f;

        [SerializeField]
        private float _probeHeight = 0.75f;

        [SerializeField]
        private float _probeHalfHeight = 0.5f;

        [SerializeField]
        private float _crawlerRadius = 0.35f;

        [SerializeField]
        private float _bossRadius = 1.2f;

        [SerializeField]
        private float _directRange = 2f;

        [SerializeField]
        private float _updateSeconds = 0.2f;

        [SerializeField]
        private float _rebakePadding = 4f;

        public float CellSize => _cellSize;

        public float HalfExtent => _halfExtent;

        public LayerMask ObstacleMask => _obstacleMask;

        public LayerMask GroundMask => _groundMask;

        public float GroundProbeTop => _groundProbeTop;

        public float GroundProbeRange => _groundProbeRange;

        public float MinGroundNormal => _minGroundNormal;

        public float ProbeHeight => _probeHeight;

        public float ProbeHalfHeight => _probeHalfHeight;

        public float CrawlerRadius => _crawlerRadius;

        public float BossRadius => _bossRadius;

        public float DirectRange => _directRange;

        public float UpdateSeconds => _updateSeconds;

        public float RebakePadding => _rebakePadding;
    }
}

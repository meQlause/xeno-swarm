using System;
using UnityEngine;

namespace ALS.Feedback
{
    [Serializable]
    public struct PickupGlowSettings
    {
        public static readonly PickupGlowSettings Default = new PickupGlowSettings
        {
            BobHeight = 0.12f,
            BobSpeed = 2.2f,
            SpinDegrees = 90f,
            PulseSpeed = 3f,
            PulseDepth = 0.35f,
            PopDistance = 1.2f,
            PopPeak = 0.9f,
            PopSeconds = 0.45f,
        };

        [SerializeField]
        private float _bobHeight;

        [SerializeField]
        private float _bobSpeed;

        [SerializeField]
        private float _spinDegrees;

        [SerializeField]
        private float _pulseSpeed;

        [SerializeField]
        private float _pulseDepth;

        [SerializeField]
        private float _popDistance;

        [SerializeField]
        private float _popPeak;

        [SerializeField]
        private float _popSeconds;

        public float BobHeight
        {
            get => _bobHeight;
            private set => _bobHeight = value;
        }

        public float BobSpeed
        {
            get => _bobSpeed;
            private set => _bobSpeed = value;
        }

        public float SpinDegrees
        {
            get => _spinDegrees;
            private set => _spinDegrees = value;
        }

        public float PulseSpeed
        {
            get => _pulseSpeed;
            private set => _pulseSpeed = value;
        }

        public float PulseDepth
        {
            get => _pulseDepth;
            private set => _pulseDepth = value;
        }

        public float PopDistance
        {
            get => _popDistance;
            private set => _popDistance = value;
        }

        public float PopPeak
        {
            get => _popPeak;
            private set => _popPeak = value;
        }

        public float PopSeconds
        {
            get => _popSeconds;
            private set => _popSeconds = value;
        }
    }
}

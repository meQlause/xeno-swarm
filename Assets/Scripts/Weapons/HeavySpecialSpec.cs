using System;
using UnityEngine;

namespace ALS.Weapons
{
    [Serializable]
    public class HeavySpecialSpec
    {
        [SerializeField]
        private float _spinUpSeconds;

        [SerializeField]
        private int _chainTargets = 3;

        [SerializeField]
        private float _chainRange = 12f;

        [SerializeField]
        private int _ricochetBounces = 3;

        [SerializeField]
        private int _maxActiveMines = 5;

        [SerializeField]
        private float _mineTriggerRadius = 1.8f;

        [SerializeField]
        private float _vortexRadius = 5f;

        [SerializeField]
        private float _vortexDuration = 3f;

        [SerializeField]
        private float _vortexPullSpeed = 6f;

        [SerializeField]
        private float _droneDuration = 45f;

        [SerializeField]
        private float _droneOrbitRadius = 2.2f;

        [SerializeField]
        private float _droneRange = 12f;

        public float SpinUpSeconds => _spinUpSeconds;

        public int ChainTargets => _chainTargets;

        public float ChainRange => _chainRange;

        public int RicochetBounces => _ricochetBounces;

        public int MaxActiveMines => _maxActiveMines;

        public float MineTriggerRadius => _mineTriggerRadius;

        public float VortexRadius => _vortexRadius;

        public float VortexDuration => _vortexDuration;

        public float VortexPullSpeed => _vortexPullSpeed;

        public float DroneDuration => _droneDuration;

        public float DroneOrbitRadius => _droneOrbitRadius;

        public float DroneRange => _droneRange;
    }
}

using System;
using UnityEngine;

namespace ALS.Core
{
    public class Decoy
    {
        private readonly float _pulseSeconds;
        private float _remaining;
        private float _sincePulse;

        public Decoy(float pulseSeconds)
        {
            _pulseSeconds = pulseSeconds;
        }

        public event Action<Vector3> Pulsed;

        public event Action<Vector3> Exploded;

        public bool IsActive { get; private set; }

        public Vector3 Position { get; private set; }

        public void Place(Vector3 point, float seconds)
        {
            Position = point;
            _remaining = seconds;
            _sincePulse = 0f;
            IsActive = true;
            Pulsed?.Invoke(point);
        }

        public void Tick(float deltaTime)
        {
            if (!IsActive)
            {
                return;
            }

            _remaining -= deltaTime;
            _sincePulse += deltaTime;
            if (_remaining <= 0f)
            {
                IsActive = false;
                Exploded?.Invoke(Position);
            }
            else if (_sincePulse >= _pulseSeconds)
            {
                _sincePulse -= _pulseSeconds;
                Pulsed?.Invoke(Position);
            }
        }
    }
}

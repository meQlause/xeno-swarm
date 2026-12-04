using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerStatus
    {
        private float _slowScale = 1f;
        private float _slowRemaining;
        private float _lureRemaining;

        public float SpeedScale => _slowRemaining > 0f ? _slowScale : 1f;

        public bool IsStunned => _slowRemaining > 0f && _slowScale <= 0f;

        public bool HasLure => _lureRemaining > 0f;

        public Vector3 LurePoint { get; private set; }

        public void Reset()
        {
            _slowScale = 1f;
            _slowRemaining = 0f;
            _lureRemaining = 0f;
        }

        public void Apply(StaggerImpulse impulse)
        {
            _slowScale = _slowRemaining > 0f ? Math.Min(_slowScale, impulse.SlowScale) : impulse.SlowScale;
            _slowRemaining = Math.Max(_slowRemaining, impulse.SlowSeconds);
        }

        public void Lure(Vector3 point, float seconds)
        {
            LurePoint = point;
            _lureRemaining = seconds;
        }

        public void Tick(float deltaTime)
        {
            _slowRemaining = Math.Max(0f, _slowRemaining - deltaTime);
            _lureRemaining = Math.Max(0f, _lureRemaining - deltaTime);
        }
    }
}

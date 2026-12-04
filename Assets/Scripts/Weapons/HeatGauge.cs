using System;

namespace ALS.Weapons
{
    public class HeatGauge
    {
        private readonly float _heatPerShot;
        private readonly float _coolDelay;
        private readonly float _coolRate;
        private readonly float _lockedCoolRate;
        private float _sinceShot;
        private float _heatScale = 1f;

        public HeatGauge(float heatPerShot, float coolDelay, float coolRate, float lockedSeconds)
        {
            _heatPerShot = heatPerShot;
            _coolDelay = coolDelay;
            _coolRate = coolRate;
            _lockedCoolRate = 1f / lockedSeconds;
        }

        public event Action<float> HeatChanged;

        public event Action Overheated;

        public event Action CooledDown;

        public float Value { get; private set; }

        public bool IsLocked { get; private set; }

        public void SetHeatScale(float scale)
        {
            _heatScale = Math.Max(0f, scale);
        }

        public void AddShot()
        {
            _sinceShot = 0f;
            Change(Math.Min(1f, Value + (_heatPerShot * _heatScale)));
            if (Value >= 1f && !IsLocked)
            {
                IsLocked = true;
                Overheated?.Invoke();
            }
        }

        public void Tick(float deltaTime)
        {
            _sinceShot += deltaTime;
            if (IsLocked)
            {
                Change(Math.Max(0f, Value - (_lockedCoolRate * deltaTime)));
                Unlock();
            }
            else
            {
                var coolSeconds = Math.Min(deltaTime, _sinceShot - _coolDelay);
                Change(Math.Max(0f, Value - (_coolRate * Math.Max(0f, coolSeconds))));
            }
        }

        private void Unlock()
        {
            if (Value <= 0f)
            {
                IsLocked = false;
                CooledDown?.Invoke();
            }
        }

        private void Change(float value)
        {
            if (Math.Abs(value - Value) > float.Epsilon)
            {
                Value = value;
                HeatChanged?.Invoke(Value);
            }
        }
    }
}

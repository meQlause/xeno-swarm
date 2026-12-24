using UnityEngine;

namespace ALS.UI
{
    public class WeaponSwapMotion
    {
        private const float FlySeconds = 0.34f;
        private const float HoldSeconds = 1.42f;
        private const float DockSeconds = 0.34f;
        private const float HopDelay = 0.02f;
        private const float HopSeconds = 0.28f;
        private const float DockedAt = HoldSeconds + DockSeconds;
        private const float SettleSeconds = 1f;
        private const float RestAge = DockedAt + SettleSeconds;
        private const float DipSize = 7f;
        private const float DipDecay = 9f;
        private const float DipSpeed = 26f;
        private const float SwayDegrees = 3.5f;
        private const float SwaySpeed = 2.1f;
        private const float PressDecay = 14f;
        private const float ArrivalDecay = 7f;
        private const float ArrivalPulse = 0.8f;

        private readonly FreezeWatch _freeze = new FreezeWatch();
        private float _age = RestAge;

        public WeaponChangeKind Kind { get; private set; }

        public float Age => _age;

        public bool IsRunning => _age < RestAge;

        public bool IsCalloutShown => _age < DockedAt && !_freeze.IsFrozen;

        public bool IsHopping => Kind != WeaponChangeKind.NewWeapon && _age < HopDelay + HopSeconds;

        public float Flight => Mathf.Clamp01(_age / FlySeconds);

        public float SinceLanding => Mathf.Max(0f, _age - FlySeconds);

        public float SinceHold => _age - HoldSeconds;

        public float Dock => SwapEase.Smooth(SinceHold / DockSeconds);

        public float Hop => SwapEase.Smooth((_age - HopDelay) / HopSeconds);

        public float SinceDocked => _age - DockedAt;

        public float Dip => Mathf.Exp(-DipDecay * SinceLanding) * Mathf.Sin(DipSpeed * SinceLanding) * DipSize;

        public float Sway => Mathf.Sin(SinceLanding * SwaySpeed) * SwayDegrees * Mathf.Clamp01(SinceLanding * 2f);

        public float Press => IsPressed ? Mathf.Exp(-PressDecay * _age) : 0f;

        public float Arrival =>
            IsRunning && SinceDocked >= 0f ? ArrivalPulse * Mathf.Exp(-ArrivalDecay * SinceDocked) : 0f;

        private bool IsPressed =>
            IsRunning && (Kind == WeaponChangeKind.Swapped || Kind == WeaponChangeKind.ReloadStopped);

        public void Show(WeaponChangeKind kind)
        {
            Kind = kind;
            _age = 0f;
        }

        public void Finish() => _age = RestAge;

        public void Step(float deltaTime, float unscaledDeltaTime)
        {
            _freeze.Step(deltaTime, unscaledDeltaTime);
            _age = Mathf.Min(RestAge, _age + deltaTime);
        }
    }
}

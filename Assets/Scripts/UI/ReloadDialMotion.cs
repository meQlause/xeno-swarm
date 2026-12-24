using UnityEngine;

namespace ALS.UI
{
    public class ReloadDialMotion
    {
        private const float PopSeconds = 0.14f;
        private const float PopScale = 1.35f;
        private const float ReadySeconds = 0.5f;
        private const float ReadyScale = 1.18f;
        private const float ReadyHoldShare = 0.5f;
        private const float CancelSeconds = 0.12f;
        private const float FreezeGraceSeconds = 0.16f;
        private const float CountSteps = 10f;
        private const float CountRounding = 0.001f;

        private float _age;
        private float _frozenSeconds;

        public ReloadDialPhase Phase { get; private set; }

        public float Fill { get; private set; }

        public int TenthsLeft { get; private set; }

        public float Alpha => _frozenSeconds > FreezeGraceSeconds ? 0f : PhaseAlpha();

        public float Scale
        {
            get
            {
                if (Phase == ReloadDialPhase.Running)
                {
                    return Mathf.Lerp(PopScale, 1f, _age / PopSeconds);
                }

                return Phase == ReloadDialPhase.Ready ? Mathf.Lerp(1f, ReadyScale, _age / ReadySeconds) : 1f;
            }
        }

        public void Run(float progress, float secondsLeft)
        {
            Enter(ReloadDialPhase.Running);
            Fill = progress;
            TenthsLeft = Mathf.CeilToInt((secondsLeft * CountSteps) - CountRounding);
        }

        public void Finish()
        {
            if (Phase == ReloadDialPhase.Running)
            {
                Enter(ReloadDialPhase.Ready);
                Fill = 1f;
                TenthsLeft = 0;
            }
        }

        public void Cancel()
        {
            if (Phase == ReloadDialPhase.Running)
            {
                Enter(ReloadDialPhase.Cancelled);
            }
        }

        public void Hide() => Enter(ReloadDialPhase.Hidden);

        public void Step(float deltaTime, float unscaledDeltaTime)
        {
            _frozenSeconds = deltaTime > 0f ? 0f : _frozenSeconds + unscaledDeltaTime;
            _age += deltaTime;
            var isReadyOver = Phase == ReloadDialPhase.Ready && _age >= ReadySeconds;
            var isCancelOver = Phase == ReloadDialPhase.Cancelled && _age >= CancelSeconds;
            if (isReadyOver || isCancelOver)
            {
                Hide();
            }
        }

        private float PhaseAlpha()
        {
            switch (Phase)
            {
                case ReloadDialPhase.Running:
                    return Mathf.Clamp01(_age / PopSeconds);
                case ReloadDialPhase.Ready:
                    return Mathf.Clamp01((1f - (_age / ReadySeconds)) / ReadyHoldShare);
                case ReloadDialPhase.Cancelled:
                    return Mathf.Clamp01(1f - (_age / CancelSeconds));
                default:
                    return 0f;
            }
        }

        private void Enter(ReloadDialPhase phase)
        {
            if (phase != Phase)
            {
                Phase = phase;
                _age = 0f;
            }
        }
    }
}

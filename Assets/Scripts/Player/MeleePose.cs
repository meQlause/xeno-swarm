using UnityEngine;

namespace ALS.Player
{
    public class MeleePose
    {
        private const float WindUpSeconds = 0.04f;
        private const float SlashSeconds = 0.10f;
        private const float RecoverSeconds = 0.10f;
        private const float TotalSeconds = WindUpSeconds + SlashSeconds + RecoverSeconds;

        private static readonly Vector3 _windUpSpine = new Vector3(-4f, -24f, 0f);
        private static readonly Vector3 _slashSpine = new Vector3(14f, 38f, 0f);
        private static readonly Vector3 _windUpArm = new Vector3(0f, -55f, 12f);
        private static readonly Vector3 _slashArm = new Vector3(10f, 75f, -28f);

        private float _elapsed;

        public Vector3 SpineEuler { get; private set; }

        public Vector3 ArmEuler { get; private set; }

        public bool IsPlaying { get; private set; }

        public void Play()
        {
            _elapsed = 0f;
            IsPlaying = true;
            Evaluate(0f);
        }

        public void Step(float deltaTime)
        {
            if (!IsPlaying || deltaTime <= 0f)
            {
                return;
            }

            _elapsed += deltaTime;
            if (_elapsed >= TotalSeconds)
            {
                IsPlaying = false;
                SpineEuler = Vector3.zero;
                ArmEuler = Vector3.zero;
                return;
            }

            Evaluate(_elapsed);
        }

        private void Evaluate(float elapsed)
        {
            if (elapsed <= WindUpSeconds)
            {
                var windRatio = Mathf.SmoothStep(0f, 1f, elapsed / WindUpSeconds);
                SpineEuler = Vector3.Lerp(Vector3.zero, _windUpSpine, windRatio);
                ArmEuler = Vector3.Lerp(Vector3.zero, _windUpArm, windRatio);
                return;
            }

            if (elapsed <= WindUpSeconds + SlashSeconds)
            {
                var raw = (elapsed - WindUpSeconds) / SlashSeconds;
                var slashRatio = 1f - ((1f - raw) * (1f - raw));
                SpineEuler = Vector3.Lerp(_windUpSpine, _slashSpine, slashRatio);
                ArmEuler = Vector3.Lerp(_windUpArm, _slashArm, slashRatio);
                return;
            }

            var recoverRatio = Mathf.SmoothStep(0f, 1f, (elapsed - WindUpSeconds - SlashSeconds) / RecoverSeconds);
            SpineEuler = Vector3.Lerp(_slashSpine, Vector3.zero, recoverRatio);
            ArmEuler = Vector3.Lerp(_slashArm, Vector3.zero, recoverRatio);
        }
    }
}

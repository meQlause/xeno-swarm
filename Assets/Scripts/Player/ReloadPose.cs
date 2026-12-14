using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class ReloadPose
    {
        private const float PulseFrequency = 38f;
        private const float PulseDegrees = 2.4f;

        private readonly PlayerFeelData _data;
        private readonly SecondOrderDynamics _gunArm;
        private readonly SecondOrderDynamics _offArm;
        private readonly SecondOrderDynamics _spine;
        private WeaponReloadStyle _style;
        private Vector3 _gunTarget;
        private Vector3 _offTarget;
        private Vector3 _spineTarget;
        private float _duration;
        private float _elapsed;
        private int _stage;
        private bool _isReloading;

        public ReloadPose(PlayerFeelData data)
        {
            _data = data;
            _gunArm = new SecondOrderDynamics(data.VentFrequency, data.VentDamping, 0f, Vector3.zero);
            _offArm = new SecondOrderDynamics(data.VentFrequency, data.VentDamping, 0f, Vector3.zero);
            _spine = new SecondOrderDynamics(data.VentFrequency * 0.7f, 0.85f, 0f, Vector3.zero);
        }

        public Vector3 ArmEuler { get; private set; }

        public Vector3 OffArmEuler { get; private set; }

        public Vector3 SpineEuler { get; private set; }

        public WeaponReloadStyle Style => _style;

        public bool IsReloading => _isReloading;

        public void Begin(float durationSeconds) => Begin(durationSeconds, WeaponReloadStyle.MagSwap);

        public void Begin(float durationSeconds, WeaponReloadStyle style)
        {
            if (durationSeconds <= 0f)
            {
                Cancel();
                return;
            }

            _style = style;
            _duration = durationSeconds;
            _elapsed = 0f;
            _stage = 0;
            _isReloading = true;
            EvaluateStyle(0f);
        }

        public void Cancel()
        {
            _isReloading = false;
            _elapsed = 0f;
            _stage = 0;
            _gunTarget = Vector3.zero;
            _offTarget = Vector3.zero;
            _spineTarget = Vector3.zero;
        }

        public void Step(float deltaTime)
        {
            if (_isReloading)
            {
                TickTimer(deltaTime);
            }

            ArmEuler = _gunArm.Update(deltaTime, _gunTarget);
            OffArmEuler = _offArm.Update(deltaTime, _offTarget);
            SpineEuler = _spine.Update(deltaTime, _spineTarget);
        }

        private static int PumpStage(float ratio)
        {
            var late = ratio >= 0.72f ? 3 : 2;
            var early = ratio >= 0.28f ? 1 : 0;
            return ratio >= 0.5f ? late : early;
        }

        private void TickTimer(float deltaTime)
        {
            _elapsed += deltaTime;
            var ratio = Mathf.Clamp01(_elapsed / _duration);
            EvaluateStyle(ratio);
            if (_elapsed >= _duration)
            {
                _isReloading = false;
                _gunTarget = Vector3.zero;
                _offTarget = Vector3.zero;
                _spineTarget = Vector3.zero;
                _gunArm.Kick(new Vector3(-_data.RackKickDegrees, 0f, 0f));
                _offArm.Kick(new Vector3(14f, -12f, 0f));
            }
        }

        private void EvaluateStyle(float ratio)
        {
            switch (_style)
            {
                case WeaponReloadStyle.PumpShell:
                    EvaluatePumpShell(ratio);
                    return;
                case WeaponReloadStyle.CanisterTwist:
                    EvaluateCanisterTwist(ratio);
                    return;
                case WeaponReloadStyle.HeavyDrum:
                    EvaluateHeavyDrum(ratio);
                    return;
                case WeaponReloadStyle.TechPulse:
                    EvaluateTechPulse(ratio);
                    return;
                default:
                    EvaluateMagSwap(ratio);
                    return;
            }
        }

        private void EvaluateMagSwap(float ratio)
        {
            _gunTarget = new Vector3(_data.ReloadPitch, 0f, _data.ReloadRoll);
            _spineTarget = new Vector3(4f, 6f, 0f);
            _offTarget = ratio < 0.3f ? new Vector3(26f, -10f, 8f) : new Vector3(-20f, 34f, -12f);
            if (_stage == 0 && ratio >= 0.55f)
            {
                _stage = 1;
                _gunArm.Kick(new Vector3(_data.ReloadBumpDegrees, 0f, 4f));
                _spine.Kick(new Vector3(5f, 0f, 0f));
            }
        }

        private void EvaluatePumpShell(float ratio)
        {
            _gunTarget = new Vector3(-18f, 6f, 24f);
            _spineTarget = new Vector3(-3f, 8f, 0f);
            var cycle = Mathf.Sin(ratio * Mathf.PI * 6f);
            _offTarget = new Vector3(-14f + (cycle * 16f), 32f, -14f);
            var nextStage = PumpStage(ratio);
            if (nextStage > _stage)
            {
                _stage = nextStage;
                _gunArm.Kick(new Vector3(-8f, 0f, -5f));
            }
        }

        private void EvaluateCanisterTwist(float ratio)
        {
            _gunTarget = new Vector3(18f, -10f, -52f);
            _spineTarget = new Vector3(6f, -8f, -4f);
            _offTarget = new Vector3(-12f, 36f, ratio < 0.55f ? -26f : 18f);
            if (_stage == 0 && ratio >= 0.55f)
            {
                _stage = 1;
                _gunArm.Kick(new Vector3(-6f, 0f, 20f));
            }
        }

        private void EvaluateHeavyDrum(float ratio)
        {
            _gunTarget = new Vector3(36f, -8f, -18f);
            _spineTarget = new Vector3(10f, -6f, 4f);
            _offTarget = ratio < 0.5f ? new Vector3(28f, 16f, -10f) : new Vector3(8f, 40f, -24f);
            if (_stage == 0 && ratio >= 0.58f)
            {
                _stage = 1;
                _gunArm.Kick(new Vector3(14f, 0f, 0f));
                _spine.Kick(new Vector3(8f, 0f, 0f));
            }
        }

        private void EvaluateTechPulse(float ratio)
        {
            var hum = ratio >= 0.3f && ratio <= 0.85f ? Mathf.Sin(_elapsed * PulseFrequency) * PulseDegrees : 0f;
            _gunTarget = new Vector3(-10f + hum, 16f, 24f);
            _spineTarget = new Vector3(2f, 10f, 0f);
            _offTarget = new Vector3(-22f, 28f, 12f);
            if (_stage == 0 && ratio >= 0.6f)
            {
                _stage = 1;
                _gunArm.Kick(new Vector3(-7f, 0f, -6f));
            }
        }
    }
}

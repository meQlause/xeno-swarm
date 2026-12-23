using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class RunPose
    {
        private readonly RunData _data;
        private readonly CarryGate _gate;
        private float _carry;
        private float _run;
        private float _ground;
        private float _calm = 1f;
        private float _support;
        private float _stride;

        public RunPose(RunData data)
        {
            _data = data;
            _gate = new CarryGate(data);
        }

        public float Carry => Mathf.SmoothStep(0f, 1f, _carry);

        public float Support => Mathf.SmoothStep(0f, 1f, _support);

        public float Run => Mathf.SmoothStep(0f, 1f, _run);

        public bool IsResting => _carry <= 0f && _run <= 0f && _support <= 0f;

        public Vector3 Offset
        {
            get
            {
                var spread = _stride * _stride;
                var height = (_data.BounceHeight * spread) - _data.GroundDrop;
                return Vector3.up * (height * Run * Mathf.SmoothStep(0f, 1f, _ground));
            }
        }

        public Vector3 HipEuler => new Vector3(0f, -_data.HipTwist * _stride, 0f) * Sway;

        public Vector3 SpineEuler
        {
            get
            {
                var twist = (_data.HipTwist + _data.ChestTwist) * _stride;
                var roll = -_data.ChestRoll * _stride;
                return new Vector3(_data.LeanDegrees, twist, roll) * Sway;
            }
        }

        public Vector3 HeadEuler =>
            new Vector3(-_data.LeanDegrees, -_data.ChestTwist * _stride, _data.ChestRoll * _stride)
            * (Sway * _data.HeadSteady);

        private float Sway => Run * Mathf.Lerp(_data.AimSwayScale, 1f, Mathf.SmoothStep(0f, 1f, _calm));

        public void Step(RunState state, float footSpread, float deltaTime)
        {
            _gate.Step(state, deltaTime);
            var isRunning = state.LocalVelocity.z >= _data.MinimumSpeed;
            var isRaised = state.IsAiming || state.IsBusy;
            _stride = Mathf.Clamp(footSpread / _data.StrideReach, -1f, 1f);
            _carry = Ease(_carry, _gate.IsCarrying, _data.LowerSeconds, deltaTime);
            _run = Ease(_run, isRunning, _data.BlendSeconds, deltaTime);
            _ground = Ease(_ground, state.IsGrounded, _data.BlendSeconds, deltaTime);
            _support = Ease(_support, !state.IsBusy, _data.LowerSeconds, deltaTime);
            _calm = Ease(_calm, !isRaised, _data.LowerSeconds, deltaTime);
        }

        public CarryGrip Grip(WeaponHoldStyle style)
        {
            var grip = _data.GripFor(style);
            var swing = new Vector3(0f, _stride * _stride, -_stride) * (_data.SwingDistance * Run);
            var turn = new Vector3(_stride * _stride, _stride, 0f) * (_data.SwingDegrees * Run);
            return new CarryGrip(grip.Hand + swing, grip.Angles + turn, grip.Support);
        }

        private float Ease(float weight, bool isOn, float riseSeconds, float deltaTime)
        {
            var seconds = isOn ? riseSeconds : _data.RaiseSeconds;
            return Mathf.MoveTowards(weight, isOn ? 1f : 0f, deltaTime / seconds);
        }
    }
}

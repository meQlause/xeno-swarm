using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class WeaponHoldPose
    {
        private const float StanceFrequency = 4.0f;
        private const float Damping = 0.85f;
        private const float BreathRate = 1.8f;
        private const float BreathSpinePitch = 0.8f;

        private readonly SecondOrderDynamics _spine;
        private readonly SecondOrderDynamics _gunArm;
        private readonly SecondOrderDynamics _offArm;
        private WeaponHoldStyle _style;
        private Vector3 _spineTarget;
        private Vector3 _gunTarget;
        private Vector3 _offTarget;
        private float _breathTime;

        public WeaponHoldPose()
        {
            _spine = new SecondOrderDynamics(StanceFrequency, Damping, 0f, Vector3.zero);
            _gunArm = new SecondOrderDynamics(StanceFrequency, Damping, 0f, Vector3.zero);
            _offArm = new SecondOrderDynamics(StanceFrequency, Damping, 0f, Vector3.zero);
            SetStyle(WeaponHoldStyle.OneHand);
        }

        public WeaponHoldStyle Style => _style;

        public Vector3 SpineEuler { get; private set; }

        public Vector3 GunArmEuler { get; private set; }

        public Vector3 OffArmEuler { get; private set; }

        public void SetStyle(WeaponHoldStyle style)
        {
            var changed = _style != style;
            _style = style;
            SelectTargets(style, out _spineTarget, out _gunTarget, out _offTarget);
            if (changed)
            {
                var weight = style == WeaponHoldStyle.HipHeavy || style == WeaponHoldStyle.ShoulderMount ? 6f : 3f;
                _gunArm.Kick(new Vector3(weight, 0f, 0f));
            }
        }

        public void Step(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            _breathTime += deltaTime;
            var breath = Mathf.Sin(_breathTime * BreathRate) * BreathSpinePitch;
            SpineEuler = _spine.Update(deltaTime, _spineTarget + new Vector3(breath, 0f, 0f));
            GunArmEuler = _gunArm.Update(deltaTime, _gunTarget);
            OffArmEuler = _offArm.Update(deltaTime, _offTarget);
        }

        private static void SelectTargets(
            WeaponHoldStyle style,
            out Vector3 spine,
            out Vector3 gunArm,
            out Vector3 offArm
        )
        {
            switch (style)
            {
                case WeaponHoldStyle.TwoHandRifle:
                    spine = new Vector3(3f, -4f, 0f);
                    gunArm = new Vector3(-3f, 4f, 0f);
                    offArm = new Vector3(-10f, 14f, 0f);
                    return;
                case WeaponHoldStyle.HipHeavy:
                    spine = new Vector3(-5f, -6f, 0f);
                    gunArm = new Vector3(14f, 4f, 0f);
                    offArm = new Vector3(10f, 14f, 0f);
                    return;
                case WeaponHoldStyle.ShoulderMount:
                    spine = new Vector3(-4f, -8f, 0f);
                    gunArm = new Vector3(-16f, 6f, 0f);
                    offArm = new Vector3(-14f, 12f, 0f);
                    return;
                case WeaponHoldStyle.TechBraced:
                    spine = new Vector3(2f, 3f, 0f);
                    gunArm = new Vector3(-4f, -4f, 0f);
                    offArm = new Vector3(-6f, 8f, 0f);
                    return;
                default:
                    spine = Vector3.zero;
                    gunArm = Vector3.zero;
                    offArm = Vector3.zero;
                    return;
            }
        }
    }
}

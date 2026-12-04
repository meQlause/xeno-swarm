using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class BodyPose
    {
        private readonly PlayerFeelData _data;
        private readonly SecondOrderDynamics _recoil;
        private readonly SecondOrderDynamics _lean;
        private readonly SecondOrderDynamics _turn;
        private readonly SecondOrderDynamics _flinch;
        private readonly SecondOrderDynamics _scale;
        private Vector3 _scaleTarget = Vector3.one;
        private bool _isPlanted;

        public BodyPose(PlayerFeelData data)
        {
            _data = data;
            _recoil = new SecondOrderDynamics(data.RecoilFrequency, data.RecoilDamping, 0f, Vector3.zero);
            _lean = new SecondOrderDynamics(data.LeanFrequency, data.LeanDamping, 0f, Vector3.zero);
            _turn = new SecondOrderDynamics(data.TurnFrequency, data.TurnDamping, 0f, Vector3.zero);
            _flinch = new SecondOrderDynamics(data.FlinchFrequency, data.FlinchDamping, 0f, Vector3.zero);
            _scale = new SecondOrderDynamics(data.ScaleFrequency, data.ScaleDamping, 0f, Vector3.one);
        }

        public Vector3 SpineOffset { get; private set; }

        public Vector3 SpineEuler { get; private set; }

        public Vector3 LeanEuler { get; private set; }

        public float YawOffset { get; private set; }

        public Vector3 Scale => _scale.Value;

        private Vector3 RestScale => _isPlanted ? _data.PlantScale : Vector3.one;

        public void SnapYaw(float yaw)
        {
            _turn.Snap(new Vector3(yaw, 0f, 0f));
        }

        public void Recoil()
        {
            _recoil.Kick(Vector3.right);
        }

        public void Flinch(Vector3 localDirection)
        {
            var pitch = localDirection.z;
            var roll = -localDirection.x;
            _flinch.Kick(new Vector3(pitch, 0f, roll) * _data.FlinchDegrees);
        }

        public void OnPlant(bool isPlanted)
        {
            _isPlanted = isPlanted;
            _scaleTarget = RestScale;
        }

        public void OnPhase(DodgePhase phase)
        {
            _scaleTarget = phase == DodgePhase.Anticipation ? _data.CrouchScale : RestScale;
            if (phase == DodgePhase.Landing)
            {
                _scale.Snap(_data.SquashScale);
            }
        }

        public void Step(float deltaTime, PoseInput input)
        {
            var kick = Mathf.Min(_recoil.Update(deltaTime, Vector3.zero).x, _data.RecoilLimit);
            SpineOffset = new Vector3(0f, 0f, -kick * _data.RecoilKick);
            SpineEuler = _flinch.Update(deltaTime, Vector3.zero) + new Vector3(-kick * _data.RecoilPitch, 0f, 0f);
            LeanEuler = _lean.Update(deltaTime, LeanTarget(input));
            var turnGoal = _turn.Value.x + Mathf.DeltaAngle(_turn.Value.x, input.Yaw);
            _turn.Update(deltaTime, new Vector3(turnGoal, 0f, 0f));
            YawOffset = Mathf.DeltaAngle(input.Yaw, _turn.Value.x);
            _scale.Update(deltaTime, _scaleTarget);
        }

        private Vector3 LeanTarget(PoseInput input)
        {
            var lean = input.LocalAcceleration / _data.LeanReferenceAcceleration;
            lean = Vector3.ClampMagnitude(lean, 1f) * _data.LeanMaxDegrees;
            var pitch = lean.z;
            var roll = -lean.x;
            return new Vector3(pitch, 0f, roll);
        }
    }
}

using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class VentPose
    {
        private readonly PlayerFeelData _data;
        private readonly SecondOrderDynamics _arm;
        private Vector3 _target;
        private bool _isVenting;
        private float _clock;

        public VentPose(PlayerFeelData data)
        {
            _data = data;
            _arm = new SecondOrderDynamics(data.VentFrequency, data.VentDamping, 0f, Vector3.zero);
        }

        public Vector3 ArmEuler { get; private set; }

        public bool IsVenting => _isVenting;

        public void Begin()
        {
            _isVenting = true;
            _target = new Vector3(_data.VentPitch, 0f, _data.VentRoll);
        }

        public void End()
        {
            _isVenting = false;
            _target = Vector3.zero;
            _arm.Kick(new Vector3(_data.RackKickDegrees, 0f, 0f));
        }

        public void Step(float deltaTime)
        {
            _clock += deltaTime;
            var shake = _isVenting ? Mathf.Sin(_clock * _data.VentShakeFrequency) * _data.VentShakeDegrees : 0f;
            ArmEuler = _arm.Update(deltaTime, _target) + new Vector3(0f, 0f, shake);
        }
    }
}

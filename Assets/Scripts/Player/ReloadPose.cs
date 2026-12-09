using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class ReloadPose
    {
        private const float MidPointFraction = 0.5f;
        private readonly PlayerFeelData _data;
        private readonly SecondOrderDynamics _arm;
        private Vector3 _target;
        private float _duration;
        private float _elapsed;
        private bool _isReloading;
        private bool _bumped;

        public ReloadPose(PlayerFeelData data)
        {
            _data = data;
            _arm = new SecondOrderDynamics(data.VentFrequency, data.VentDamping, 0f, Vector3.zero);
        }

        public Vector3 ArmEuler { get; private set; }

        public bool IsReloading => _isReloading;

        public void Begin(float durationSeconds)
        {
            if (durationSeconds <= 0f)
            {
                Cancel();
                return;
            }

            _duration = durationSeconds;
            _elapsed = 0f;
            _bumped = false;
            _isReloading = true;
            _target = new Vector3(_data.ReloadPitch, 0f, _data.ReloadRoll);
        }

        public void Cancel()
        {
            _isReloading = false;
            _elapsed = 0f;
            _bumped = false;
            _target = Vector3.zero;
        }

        public void Step(float deltaTime)
        {
            if (_isReloading)
            {
                TickTimer(deltaTime);
            }

            ArmEuler = _arm.Update(deltaTime, _target);
        }

        private void TickTimer(float deltaTime)
        {
            _elapsed += deltaTime;
            if (!_bumped && _elapsed >= _duration * MidPointFraction)
            {
                _bumped = true;
                _arm.Kick(new Vector3(_data.ReloadBumpDegrees, 0f, 0f));
            }

            if (_elapsed >= _duration)
            {
                _isReloading = false;
                _target = Vector3.zero;
                _arm.Kick(new Vector3(-_data.RackKickDegrees, 0f, 0f));
            }
        }
    }
}

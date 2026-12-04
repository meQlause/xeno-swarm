using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerPose
    {
        private const float RestEpsilon = 0.01f;

        private readonly CrawlerFeelData _data;
        private readonly float _windUpSeconds;
        private readonly SecondOrderDynamics _roll;
        private readonly SecondOrderDynamics _punch;
        private readonly SecondOrderDynamics _emerge;
        private AttackPhase _phase;
        private float _phaseTime;
        private float _sinceStrike;
        private Vector3 _launchVelocity;
        private float _launchTime;
        private float _emergeRemaining;
        private float _punchRemaining;
        private bool _isLaunching;

        public CrawlerPose(CrawlerFeelData data, float windUpSeconds)
        {
            _data = data;
            _windUpSeconds = windUpSeconds;
            _roll = new SecondOrderDynamics(data.RollFrequency, data.RollDamping, 0f, Vector3.zero);
            _punch = new SecondOrderDynamics(data.PunchFrequency, data.PunchDamping, 0f, Vector3.one);
            _emerge = new SecondOrderDynamics(data.EmergeFrequency, data.EmergeDamping, 0f, Vector3.zero);
        }

        public bool HasLaunchEnded => _isLaunching && _launchTime >= _data.LaunchSeconds;

        public Vector3 Offset { get; private set; }

        public float RollDegrees { get; private set; }

        public float SpinDegrees { get; private set; }

        public Vector3 Scale => _punch.Value;

        public bool IsMoving { get; private set; }

        public bool NeedsApply { get; private set; }

        public void Begin()
        {
            _emerge.Snap(Vector3.down * _data.EmergeDepth);
            _emergeRemaining = _data.SettleSeconds;
            _punchRemaining = 0f;
            IsMoving = true;
            NeedsApply = true;
            _punch.Snap(Vector3.one);
            _roll.Snap(Vector3.zero);
            _phase = AttackPhase.Chase;
            _phaseTime = 0f;
            _sinceStrike = float.PositiveInfinity;
            Land();
        }

        public void Punch(bool isCrit)
        {
            var strength = _data.PunchScale * (isCrit ? _data.CritPunchMultiplier : 1f);
            _punch.Kick(Vector3.one * strength);
            _punchRemaining = _data.SettleSeconds;
        }

        public void Launch(Vector3 localDirection)
        {
            _launchVelocity = (localDirection.normalized + Vector3.up).normalized * _data.LaunchSpeed;
            _launchTime = 0f;
            _isLaunching = true;
        }

        public void Land()
        {
            _isLaunching = false;
            SpinDegrees = 0f;
        }

        public void Step(float deltaTime, float yawRate, AttackPhase phase)
        {
            TrackPhase(deltaTime, phase);
            RollDegrees = StepRoll(deltaTime, yawRate);
            StepPunch(deltaTime);
            Offset = new Vector3(0f, StepEmerge(deltaTime), AttackOffset()) + LaunchOffset(deltaTime);
            var wasMoving = IsMoving;
            IsMoving = Offset.sqrMagnitude > 0f || RollDegrees != 0f || SpinDegrees != 0f || Scale != Vector3.one;
            NeedsApply = wasMoving || IsMoving;
        }

        private float StepRoll(float deltaTime, float yawRate)
        {
            var bank = Mathf.Clamp(yawRate / _data.RollReferenceYawRate, -1f, 1f) * _data.RollMaxDegrees;
            if (Mathf.Abs(bank) < RestEpsilon && Mathf.Abs(_roll.Value.x) < RestEpsilon)
            {
                _roll.Snap(Vector3.zero);
                return 0f;
            }

            return _roll.Update(deltaTime, new Vector3(-bank, 0f, 0f)).x;
        }

        private void StepPunch(float deltaTime)
        {
            if (_punchRemaining <= 0f)
            {
                return;
            }

            _punchRemaining -= deltaTime;
            _punch.Update(deltaTime, Vector3.one);
            if (_punchRemaining <= 0f)
            {
                _punch.Snap(Vector3.one);
            }
        }

        private float StepEmerge(float deltaTime)
        {
            if (_emergeRemaining <= 0f)
            {
                return 0f;
            }

            _emergeRemaining -= deltaTime;
            return _emerge.Update(deltaTime, Vector3.zero).y;
        }

        private void TrackPhase(float deltaTime, AttackPhase phase)
        {
            _phaseTime += deltaTime;
            _sinceStrike += deltaTime;
            if (phase == _phase)
            {
                return;
            }

            _phase = phase;
            _phaseTime = 0f;
            _sinceStrike = phase == AttackPhase.Strike ? 0f : _sinceStrike;
        }

        private float AttackOffset()
        {
            var lungeEnd = _data.LungeSeconds + _data.RecoverSeconds;
            if (_sinceStrike >= lungeEnd)
            {
                var wind = _phase == AttackPhase.WindUp ? Mathf.Clamp01(_phaseTime / _windUpSeconds) : 0f;
                return -_data.WindUpBackoff * Mathf.SmoothStep(0f, 1f, wind);
            }

            if (_sinceStrike < _data.LungeSeconds)
            {
                var progress = _sinceStrike / _data.LungeSeconds;
                return Mathf.Lerp(-_data.WindUpBackoff, _data.LungeDistance, progress * progress * progress);
            }

            var recover = (_sinceStrike - _data.LungeSeconds) / _data.RecoverSeconds;
            return Mathf.Lerp(_data.LungeDistance, 0f, Mathf.SmoothStep(0f, 1f, recover));
        }

        private Vector3 LaunchOffset(float deltaTime)
        {
            if (!_isLaunching)
            {
                return Vector3.zero;
            }

            _launchTime = Mathf.Min(_launchTime + deltaTime, _data.LaunchSeconds);
            SpinDegrees = _data.LaunchSpinDegrees * _launchTime;
            var drop = 0.5f * _data.LaunchGravity * _launchTime * _launchTime;
            return (_launchVelocity * _launchTime) + (Vector3.down * drop);
        }
    }
}

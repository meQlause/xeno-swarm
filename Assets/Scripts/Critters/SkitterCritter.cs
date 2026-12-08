using UnityEngine;

namespace ALS.Critters
{
    public class SkitterCritter : CritterBase
    {
        [SerializeField]
        private CritterAnimDriver _anim;

        private FleeTimer _flee;
        private Vector3 _home;
        private Vector3 _target;
        private float _pause;

        protected override void Begin()
        {
            _flee = new FleeTimer(Data.CalmSeconds);
            _home = transform.position;
            _target = transform.position;
            if (_anim == null)
            {
                _anim = GetComponentInChildren<CritterAnimDriver>();
            }
        }

        protected override void Tick(float deltaTime)
        {
            var position = transform.position;
            var threatened = Player != null && CritterRules.IsThreatened(position, Player.position, Data.FleeRadius);
            _flee.Tick(deltaTime, threatened);
            if (_flee.IsFleeing)
            {
                Move(CritterRules.FleeDirection(position, Player.position), Data.FleeSpeed, deltaTime);
                _anim?.Apply(Data.FleeSpeed, true, false);
                return;
            }

            Wander(position, deltaTime);
        }

        private void Wander(Vector3 position, float deltaTime)
        {
            if (_pause > 0f)
            {
                _pause -= deltaTime;
                _anim?.Apply(0f, false, false);
                return;
            }

            var toTarget = _target - position;
            var step = Data.WanderSpeed * deltaTime;
            if (toTarget.sqrMagnitude < step * step)
            {
                _pause = Random.Range(Data.WanderPause.x, Data.WanderPause.y);
                _target = CritterRules.WanderPoint(_home, Data.WanderRadius, Random.value, Random.value);
                _anim?.Apply(0f, false, false);
                return;
            }

            Move(toTarget.normalized, Data.WanderSpeed, deltaTime);
            _anim?.Apply(Data.WanderSpeed, false, false);
        }

        private void Move(Vector3 direction, float speed, float deltaTime)
        {
            transform.position += direction * (speed * deltaTime);
            var look = Quaternion.LookRotation(direction);
            var blend = 1f - Mathf.Exp(-Data.TurnSharpness * deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, blend);
        }
    }
}

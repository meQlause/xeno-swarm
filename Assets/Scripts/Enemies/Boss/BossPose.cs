using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public class BossPose
    {
        private readonly BossFeelData _data;
        private readonly SecondOrderDynamics _spring;
        private bool _hasSlammed;

        public BossPose(BossFeelData data)
        {
            _data = data;
            _spring = new SecondOrderDynamics(data.Frequency, data.Damping, 0f, Vector3.zero);
        }

        public float Pitch { get; private set; }

        public float Lift { get; private set; }

        public void Slam()
        {
            _hasSlammed = true;
            _spring.Kick(new Vector3(_data.SlamPitch, -_data.SlamDrop, 0f));
        }

        public void Step(float deltaTime, BossAttack attack)
        {
            _hasSlammed &= attack == BossAttack.Stomp;
            var value = _spring.Update(deltaTime, Target(attack));
            Pitch = value.x;
            Lift = value.y;
        }

        private Vector3 Target(BossAttack attack)
        {
            if (attack == BossAttack.Roar)
            {
                return new Vector3(_data.RoarPitch, _data.RoarLift, 0f);
            }

            var isWindingUp = attack == BossAttack.Stomp && !_hasSlammed;
            return isWindingUp ? new Vector3(_data.AnticipationPitch, _data.AnticipationLift, 0f) : Vector3.zero;
        }
    }
}

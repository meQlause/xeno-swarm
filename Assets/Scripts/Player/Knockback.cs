using UnityEngine;

namespace ALS.Player
{
    public class Knockback
    {
        private readonly float _distance;
        private readonly float _decay;
        private Vector3 _velocity;

        public Knockback(float distance, float decay)
        {
            _distance = distance;
            _decay = decay;
        }

        public void Hit(Vector3 direction)
        {
            direction.y = 0f;
            _velocity += direction.normalized * (_distance * _decay);
        }

        public Vector3 Step(float deltaTime)
        {
            var remaining = Mathf.Exp(-_decay * deltaTime);
            var displacement = _velocity * ((1f - remaining) / _decay);
            _velocity *= remaining;
            return displacement;
        }
    }
}

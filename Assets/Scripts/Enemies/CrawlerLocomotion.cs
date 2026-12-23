using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerLocomotion
    {
        private readonly CrawlerFeelData _feel;
        private readonly float _turnSpeed;
        private readonly float _knockback;
        private readonly float _knockSeconds;
        private Vector3 _kick;
        private float _kickSpeed;
        private float _staggerRemaining;

        public CrawlerLocomotion(CrawlerFeelData feel, float turnSpeed, float knockback, float knockSeconds)
        {
            _feel = feel;
            _turnSpeed = turnSpeed;
            _knockback = knockback;
            _knockSeconds = knockSeconds;
        }

        public Vector3 Velocity { get; private set; }

        public Vector3 Kick => _kick;

        public void Reset()
        {
            Velocity = Vector3.zero;
            _kick = Vector3.zero;
            _kickSpeed = 0f;
            _staggerRemaining = 0f;
        }

        public void Hit(Vector3 direction)
        {
            StartKick(direction.normalized * _knockback, _knockSeconds);
            _staggerRemaining = _feel.StaggerSeconds;
        }

        public void Push(Vector3 displacement)
        {
            StartKick(displacement, _feel.PushSeconds);
        }

        public Vector3 Hold(Vector3 heading)
        {
            Velocity = Vector3.zero;
            return heading;
        }

        public Vector3 Advance(float deltaTime, Vector3 desired)
        {
            var scale = _staggerRemaining > 0f ? _feel.StaggerSpeedScale : 1f;
            _staggerRemaining -= deltaTime;
            Velocity = Vector3.MoveTowards(Velocity, desired * scale, _feel.Acceleration * deltaTime);
            return Velocity;
        }

        public Vector3 KickStep(float deltaTime)
        {
            var step = Vector3.ClampMagnitude(_kick, _kickSpeed * deltaTime);
            _kick -= step;
            return step;
        }

        public float Turn(Transform body, Vector3 heading, float deltaTime, float turnScale = 1f)
        {
            var before = body.eulerAngles.y;
            if (!HeadingTurn.Apply(body, heading, _turnSpeed * turnScale * deltaTime))
            {
                return 0f;
            }

            return Mathf.DeltaAngle(before, body.eulerAngles.y) / deltaTime;
        }

        private void StartKick(Vector3 displacement, float seconds)
        {
            _kick = displacement;
            _kickSpeed = displacement.magnitude / seconds;
        }
    }
}

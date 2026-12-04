using UnityEngine;

namespace ALS.Player
{
    public class MoveRules
    {
        private readonly float _maxSpeed;
        private readonly float _acceleration;
        private readonly float _deceleration;
        private readonly float _deadZone;

        public MoveRules(float maxSpeed, float acceleration, float deceleration, float deadZone)
        {
            _maxSpeed = maxSpeed;
            _acceleration = acceleration;
            _deceleration = deceleration;
            _deadZone = deadZone;
        }

        public static Vector3 ToWorld(Vector2 stick, float viewYaw)
        {
            return Quaternion.Euler(0f, viewYaw, 0f) * new Vector3(stick.x, 0f, stick.y);
        }

        public static float SpeedScale(float bonus, bool isFiring, float firingScale)
        {
            return (1f + bonus) * (isFiring ? firingScale : 1f);
        }

        public static Vector3 ClampToArena(Vector3 position, Vector2 center, float radius)
        {
            var offset = new Vector2(position.x - center.x, position.z - center.y);
            if (offset.sqrMagnitude <= radius * radius)
            {
                return position;
            }

            offset = offset.normalized * radius;
            return new Vector3(center.x + offset.x, position.y, center.y + offset.y);
        }

        public Vector3 Step(Vector3 velocity, Vector3 worldStick, float deltaTime, float speedScale)
        {
            var target = TargetVelocity(worldStick, speedScale);
            var rate = target.sqrMagnitude > 0f ? _acceleration : _deceleration;
            return Vector3.MoveTowards(velocity, target, rate * deltaTime);
        }

        private Vector3 TargetVelocity(Vector3 worldStick, float speedScale)
        {
            var magnitude = worldStick.magnitude;
            if (magnitude <= _deadZone)
            {
                return Vector3.zero;
            }

            var strength = Mathf.Clamp01((magnitude - _deadZone) / (1f - _deadZone));
            return worldStick / magnitude * (strength * _maxSpeed * speedScale);
        }
    }
}

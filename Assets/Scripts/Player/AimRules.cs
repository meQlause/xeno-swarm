using UnityEngine;

namespace ALS.Player
{
    public class AimRules
    {
        private readonly float _threshold;
        private readonly float _turnSpeed;
        private readonly float _idleSpeed;

        public AimRules(float threshold, float turnSpeed, float idleSpeed)
        {
            _threshold = threshold;
            _turnSpeed = turnSpeed;
            _idleSpeed = idleSpeed;
        }

        public bool IsAiming(Vector2 stick)
        {
            return stick.magnitude > _threshold;
        }

        public float Step(float yaw, Vector3 aimDirection, Vector3 velocity, float deltaTime)
        {
            var desired = yaw;
            if (aimDirection.sqrMagnitude > 0f)
            {
                desired = YawOf(aimDirection);
            }
            else if (velocity.magnitude > _idleSpeed)
            {
                desired = YawOf(velocity);
            }

            return Mathf.MoveTowardsAngle(yaw, desired, _turnSpeed * deltaTime);
        }

        private static float YawOf(Vector3 direction)
        {
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }
    }
}

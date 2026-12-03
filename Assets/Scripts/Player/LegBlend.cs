using UnityEngine;

namespace ALS.Player
{
    public static class LegBlend
    {
        public static Vector2 Compute(Vector3 velocity, float yaw, float maxSpeed, float idleSpeed)
        {
            if (velocity.magnitude < idleSpeed)
            {
                return Vector2.zero;
            }

            var local = Quaternion.Euler(0f, -yaw, 0f) * velocity;
            return Vector2.ClampMagnitude(new Vector2(local.x, local.z) / maxSpeed, 1f);
        }
    }
}

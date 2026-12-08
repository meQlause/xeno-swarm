using UnityEngine;

namespace ALS.Weapons
{
    public static class RicochetRules
    {
        public static Vector3 ReflectFlat(Vector3 direction, Vector3 normal)
        {
            var flatDirection = new Vector3(direction.x, 0f, direction.z).normalized;
            var flatNormal = new Vector3(normal.x, 0f, normal.z).normalized;
            if (flatNormal.sqrMagnitude <= Mathf.Epsilon)
            {
                return -flatDirection;
            }

            var reflected = Vector3.Reflect(flatDirection, flatNormal);
            reflected.y = 0f;
            return reflected.sqrMagnitude > Mathf.Epsilon ? reflected.normalized : -flatDirection;
        }

        public static bool CanBounce(int bouncesLeft)
        {
            return bouncesLeft > 0;
        }
    }
}

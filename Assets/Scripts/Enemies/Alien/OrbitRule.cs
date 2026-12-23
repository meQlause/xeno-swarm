using UnityEngine;

namespace ALS.Enemies
{
    public static class OrbitRule
    {
        public static Vector3 Heading(Vector3 toTarget, float radius, float side)
        {
            var inward = toTarget.normalized;
            var tangent = Vector3.Cross(Vector3.up, inward) * side;
            var pull = Mathf.Clamp((toTarget.magnitude - radius) / radius, -1f, 1f);
            return (tangent + (inward * pull)).normalized;
        }
    }
}

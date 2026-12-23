using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct BossSight
    {
        public BossSight(Vector3 origin, Vector3 target, Vector3 facing)
        {
            Origin = origin;
            Target = target;
            var toTarget = Vector3.ProjectOnPlane(target - origin, Vector3.up);
            Heading = toTarget.sqrMagnitude > Mathf.Epsilon ? toTarget.normalized : facing;
        }

        public Vector3 Origin { get; }

        public Vector3 Target { get; }

        public Vector3 Heading { get; }
    }
}

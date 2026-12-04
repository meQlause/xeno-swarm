using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct Cone
    {
        private readonly Vector3 _origin;
        private readonly Vector3 _forward;
        private readonly float _range;
        private readonly float _halfAngle;

        public Cone(Vector3 origin, Vector3 forward, float range, float halfAngle)
        {
            _origin = origin;
            _forward = new Vector3(forward.x, 0f, forward.z);
            _range = range;
            _halfAngle = halfAngle;
        }

        public bool Contains(Vector3 point)
        {
            var offset = point - _origin;
            offset.y = 0f;
            if (offset.sqrMagnitude > _range * _range)
            {
                return false;
            }

            return offset.sqrMagnitude < Mathf.Epsilon || Vector3.Angle(_forward, offset) <= _halfAngle;
        }
    }
}

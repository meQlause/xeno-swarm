using UnityEngine;

namespace ALS.Enemies
{
    public sealed class FacingArmor
    {
        private const float HalfTurn = 180f;

        private readonly ArmorTuning _tuning;

        public FacingArmor(ArmorTuning tuning)
        {
            _tuning = tuning;
        }

        public static float AngleFromFront(Vector3 facing, Vector3 toSource)
        {
            facing.y = 0f;
            toSource.y = 0f;
            return Vector3.Angle(facing, toSource);
        }

        public bool IsFacing(Vector3 facing, Vector3 toTarget)
        {
            return AngleFromFront(facing, toTarget) <= _tuning.FrontHalfAngle;
        }

        public float Scale(Vector3 facing, Vector3 hitDirection)
        {
            if (hitDirection.x == 0f && hitDirection.z == 0f)
            {
                return 1f;
            }

            var angle = AngleFromFront(facing, -hitDirection);
            if (angle <= _tuning.FrontHalfAngle)
            {
                return _tuning.FrontScale;
            }

            return angle >= HalfTurn - _tuning.BackHalfAngle ? _tuning.BackScale : 1f;
        }
    }
}

using UnityEngine;

namespace ALS.Game
{
    public sealed class ChapterWater : MonoBehaviour
    {
        [SerializeField]
        private Vector2 _halfSize;

        [SerializeField]
        private bool _isEllipse;

        [SerializeField]
        private float _speed = 0.7f;

        [SerializeField]
        private int _damagePerSecond;

        public float Speed => _speed;
        public int DamagePerSecond => _damagePerSecond;

        public bool IsSubmerged(Vector3 position)
        {
            if (position.y > transform.position.y + 0.35f)
            {
                return false;
            }

            var local = transform.InverseTransformPoint(position);
            var relative = new Vector2(local.x / _halfSize.x, local.z / _halfSize.y);
            return _isEllipse
                ? relative.sqrMagnitude <= 1f
                : Mathf.Abs(relative.x) <= 1f && Mathf.Abs(relative.y) <= 1f;
        }
    }
}

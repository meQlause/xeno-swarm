using UnityEngine;

namespace ALS.UI
{
    [DefaultExecutionOrder(1000)]
    public class ScreenFollower : MonoBehaviour
    {
        private const float BodyHeight = 0.9f;

        private Camera _camera;
        private Transform _target;

        public void Follow(Camera view, Transform target)
        {
            _camera = view;
            _target = target;
        }

        private void LateUpdate()
        {
            var screen = _camera.WorldToScreenPoint(_target.position + (Vector3.up * BodyHeight));
            transform.position = new Vector3(screen.x, screen.y, 0f);
        }
    }
}

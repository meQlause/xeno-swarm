using UnityEngine;

namespace ALS.Player
{
    public class EnemyPushOut
    {
        private const float MinOffset = 0.01f;

        private readonly CharacterController _body;
        private readonly LayerMask _enemyMask;
        private readonly Collider[] _hits;
        private bool _isFloating;

        public EnemyPushOut(CharacterController body, LayerMask enemyMask, int capacity)
        {
            _body = body;
            _enemyMask = enemyMask;
            _hits = new Collider[capacity];
        }

        private Vector3 Center => _body.transform.TransformPoint(_body.center);

        public void Float()
        {
            _isFloating = true;
            PassThrough(true);
        }

        public void Land(float distance)
        {
            _isFloating = false;
            var count = Gather();
            PassThrough(IsBuried(count));
            Push(count, distance);
        }

        public void Step(float distance)
        {
            if (_isFloating)
            {
                return;
            }

            var count = Gather();
            var isBuried = IsBuried(count);
            PassThrough(isBuried);
            if (isBuried)
            {
                Push(count, distance);
            }
        }

        private int Gather() => Physics.OverlapSphereNonAlloc(Center, _body.radius, _hits, _enemyMask);

        private void PassThrough(bool isOpen) => _body.excludeLayers = isOpen ? _enemyMask : default;

        private bool IsBuried(int count)
        {
            var height = Center.y;
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].bounds.center.y > height)
                {
                    return true;
                }
            }

            return false;
        }

        private void Push(int count, float distance)
        {
            var center = Center;
            var push = Vector3.zero;
            for (var index = 0; index < count; index++)
            {
                var enemy = _hits[index].transform;
                var away = Vector3.ProjectOnPlane(center - enemy.position, Vector3.up);
                push += away.magnitude > MinOffset ? away.normalized : enemy.right;
            }

            _body.Move(Vector3.ClampMagnitude(push, 1f) * distance);
        }
    }
}

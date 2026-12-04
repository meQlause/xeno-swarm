using UnityEngine;

namespace ALS.Player
{
    public class EnemyPushOut
    {
        private readonly CharacterController _body;
        private readonly LayerMask _enemyMask;
        private readonly Collider[] _hits;

        public EnemyPushOut(CharacterController body, LayerMask enemyMask, int capacity)
        {
            _body = body;
            _enemyMask = enemyMask;
            _hits = new Collider[capacity];
        }

        public void Apply(float distance)
        {
            var center = _body.transform.TransformPoint(_body.center);
            var count = Physics.OverlapSphereNonAlloc(center, _body.radius, _hits, _enemyMask);
            var push = Vector3.zero;
            for (var index = 0; index < count; index++)
            {
                var away = center - _hits[index].transform.position;
                away.y = 0f;
                push += away.normalized;
            }

            _body.Move(Vector3.ClampMagnitude(push, 1f) * distance);
        }
    }
}

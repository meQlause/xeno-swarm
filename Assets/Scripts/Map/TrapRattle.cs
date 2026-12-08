using UnityEngine;

namespace ALS.Map
{
    public class TrapRattle : MonoBehaviour
    {
        [SerializeField]
        private Transform _model;

        [SerializeField]
        private float _radius = 9f;

        [SerializeField]
        private float _amplitude = 0.04f;

        [SerializeField]
        private float _frequency = 38f;

        private Transform _player;
        private Vector3 _home;

        public void Bind(Transform player)
        {
            _player = player;
            _home = _model.localPosition;
        }

        private void Update()
        {
            if (_player == null)
            {
                return;
            }

            var isNear = PropRules.IsWithin(transform.position, _player.position, _radius);
            var shake = isNear ? Mathf.Sin(Time.time * _frequency) * _amplitude : 0f;
            _model.localPosition = _home + new Vector3(shake, 0f, 0f);
        }
    }
}

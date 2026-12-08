using ALS.Player;
using UnityEngine;

namespace ALS.Critters
{
    public abstract class CritterBase : MonoBehaviour
    {
        private const float DefaultCullDistance = 40f;

        [SerializeField]
        private CritterData _data;

        private Transform _player;
        private float _cullSquared;

        protected CritterData Data => _data;
        protected Transform Player => _player;

        public void BindPlayer(Transform player)
        {
            _player = player;
        }

        protected abstract void Begin();

        protected abstract void Tick(float deltaTime);

        private void Start()
        {
            if (_player == null)
            {
                var controller = FindAnyObjectByType<PlayerController>();
                _player = controller != null ? controller.transform : null;
            }

            var cull = _data != null ? _data.CullDistance : DefaultCullDistance;
            _cullSquared = cull * cull;
            Begin();
        }

        private void Update()
        {
            if (_player != null && (_player.position - transform.position).sqrMagnitude > _cullSquared)
            {
                return;
            }

            Tick(Time.deltaTime);
        }
    }
}

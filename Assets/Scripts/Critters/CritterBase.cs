using ALS.Player;
using UnityEngine;

namespace ALS.Critters
{
    public abstract class CritterBase : MonoBehaviour
    {
        [SerializeField]
        private CritterData _data;

        private Transform _player;
        private float _cullSquared;

        protected CritterData Data => _data;
        protected Transform Player => _player;

        protected abstract void Begin();

        protected abstract void Tick(float deltaTime);

        private void Start()
        {
            var controller = FindAnyObjectByType<PlayerController>();
            _player = controller != null ? controller.transform : null;
            _cullSquared = _data.CullDistance * _data.CullDistance;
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

using UnityEngine;

namespace ALS.Feedback
{
    public class AmbientScatter : MonoBehaviour
    {
        private const float DefaultAreaSize = 32f;
        private const int DefaultSeed = 101;

        [SerializeField]
        private Bounds _area = new Bounds(Vector3.zero, new Vector3(DefaultAreaSize, 0f, DefaultAreaSize));

        [SerializeField]
        private int _seed = DefaultSeed;

        [SerializeField]
        private AmbientKind _biomeDrift = AmbientKind.DriftingSpores;

        [SerializeField]
        private bool _bindOnStart;

        [SerializeField]
        private AmbientEmitterPool _pool;

        private bool _isBound;

        public void Bind(Bounds area, int seed, AmbientKind biomeDrift)
        {
            _area = area;
            _seed = seed;
            _biomeDrift = biomeDrift;
            if (_pool == null)
            {
                _pool = GetComponent<AmbientEmitterPool>();
                if (_pool == null)
                {
                    _pool = gameObject.AddComponent<AmbientEmitterPool>();
                }
            }

            _pool.ClearAll();
            var placements = AmbientScatterRules.Scatter(_area, _seed, _biomeDrift);
            for (var index = 0; index < placements.Length; index++)
            {
                _pool.Spawn(placements[index]);
            }

            _isBound = true;
        }

        private void Start()
        {
            if (_bindOnStart && !_isBound)
            {
                Bind(_area, _seed, _biomeDrift);
            }
        }

        private void Update()
        {
            if (_pool != null)
            {
                _pool.Tick(Time.deltaTime);
            }
        }
    }
}

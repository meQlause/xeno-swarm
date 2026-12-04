using ALS.Core;
using UnityEngine;

namespace ALS.Feedback
{
    public class LandingDust : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem _dustPrefab;

        private EffectPool _pool;

        public void Bind(ISpawner spawner, int poolSize)
        {
            _pool = new EffectPool(_dustPrefab, poolSize, spawner);
        }

        public void Play(Vector3 position)
        {
            _pool.Play(position, Quaternion.identity);
        }

        private void Update()
        {
            _pool.Recycle();
        }
    }
}

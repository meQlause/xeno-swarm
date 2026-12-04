using ALS.Core;
using UnityEngine;

namespace ALS.Feedback
{
    public class RollFx : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem _burstPrefab;

        [SerializeField]
        private ParticleSystem _trailPrefab;

        private ParticleSystem _trail;
        private EffectPool _bursts;

        public void Bind(ISpawner spawner, int poolSize)
        {
            _trail = spawner.Spawn(_trailPrefab);
            _bursts = new EffectPool(_burstPrefab, poolSize, spawner);
        }

        public void Begin(Vector3 direction)
        {
            var kickback = Quaternion.LookRotation(-direction + Vector3.up);
            _bursts.Play(transform.position, kickback);
            _trail.transform.position = transform.position;
            _trail.Play();
        }

        public void End()
        {
            _trail.Stop();
        }

        private void LateUpdate()
        {
            _bursts.Recycle();
            if (_trail.isEmitting)
            {
                _trail.transform.position = transform.position;
            }
        }
    }
}

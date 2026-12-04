using ALS.Core;
using UnityEngine;

namespace ALS.Feedback
{
    [DefaultExecutionOrder(100)]
    public class JetFx : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem _plumePrefab;

        [SerializeField]
        private ParticleSystem _puffPrefab;

        [SerializeField]
        private Transform _leftFoot;

        [SerializeField]
        private Transform _rightFoot;

        private ParticleSystem _leftPlume;
        private ParticleSystem _rightPlume;
        private EffectPool _puffs;

        public void Bind(ISpawner spawner, int puffPoolSize)
        {
            _leftPlume = spawner.Spawn(_plumePrefab);
            _rightPlume = spawner.Spawn(_plumePrefab);
            _puffs = new EffectPool(_puffPrefab, puffPoolSize, spawner);
        }

        public void Begin()
        {
            _leftPlume.Play();
            _rightPlume.Play();
        }

        public void End()
        {
            _leftPlume.Stop();
            _rightPlume.Stop();
        }

        public void Puff(Vector3 position)
        {
            _puffs.Play(position, Quaternion.identity);
        }

        private static void Follow(ParticleSystem plume, Transform foot)
        {
            plume.transform.SetPositionAndRotation(foot.position, Quaternion.LookRotation(Vector3.down));
        }

        private void LateUpdate()
        {
            _puffs.Recycle();
            if (_leftPlume.isEmitting || _rightPlume.isEmitting)
            {
                Follow(_leftPlume, _leftFoot);
                Follow(_rightPlume, _rightFoot);
            }
        }
    }
}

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
        private ParticleSystem _blastPrefab;

        [SerializeField]
        private ParticleSystem _emberPrefab;

        [SerializeField]
        private RollFx _roll;

        [SerializeField]
        private Transform _leftFoot;

        [SerializeField]
        private Transform _rightFoot;

        private ParticleSystem _leftPlume;
        private ParticleSystem _rightPlume;
        private ParticleSystem _embers;
        private EffectPool _puffs;
        private EffectPool _blasts;

        public RollFx Roll => _roll;

        public void Bind(ISpawner spawner, int puffPoolSize)
        {
            _leftPlume = spawner.Spawn(_plumePrefab);
            _rightPlume = spawner.Spawn(_plumePrefab);
            _embers = spawner.Spawn(_emberPrefab);
            _puffs = new EffectPool(_puffPrefab, puffPoolSize, spawner);
            _blasts = new EffectPool(_blastPrefab, puffPoolSize, spawner);
            _roll.Bind(spawner, puffPoolSize);
        }

        public void Begin()
        {
            _blasts.Play(transform.position, Quaternion.identity);
            _leftPlume.Play();
            _rightPlume.Play();
        }

        public void Hang()
        {
            StopPlumes();
            _embers.Play();
        }

        public void End()
        {
            StopPlumes();
            _embers.Stop();
        }

        public void Puff(Vector3 position)
        {
            _puffs.Play(position, Quaternion.identity);
        }

        private static void Follow(ParticleSystem plume, Transform foot)
        {
            plume.transform.SetPositionAndRotation(foot.position, Quaternion.LookRotation(Vector3.down));
        }

        private void StopPlumes()
        {
            _leftPlume.Stop();
            _rightPlume.Stop();
        }

        private void LateUpdate()
        {
            _puffs.Recycle();
            _blasts.Recycle();
            if (_leftPlume.isEmitting || _rightPlume.isEmitting)
            {
                Follow(_leftPlume, _leftFoot);
                Follow(_rightPlume, _rightFoot);
            }

            if (_embers.isEmitting)
            {
                _embers.transform.position = (_leftFoot.position + _rightFoot.position) * 0.5f;
            }
        }
    }
}

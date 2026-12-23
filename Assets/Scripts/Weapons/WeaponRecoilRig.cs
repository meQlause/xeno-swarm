using UnityEngine;

namespace ALS.Weapons
{
    public class WeaponRecoilRig : MonoBehaviour
    {
        [SerializeField]
        private Transform _target;

        [SerializeField]
        private float _maxOffset = 0.15f;

        [SerializeField]
        private float _recoverySpeed = 12f;

        private RecoilSpring _spring;
        private Vector3 _restPosition;

        public void Kick(float distance)
        {
            EnsureInitialized();
            _spring.Kick(distance);
            ApplyOffset();
        }

        public void ResetOffset()
        {
            if (_spring == null)
            {
                return;
            }

            _spring.Reset();
            ApplyOffset();
        }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void Update()
        {
            if (_spring == null || _spring.Offset <= 0f)
            {
                return;
            }

            _spring.Tick(Time.deltaTime);
            ApplyOffset();
        }

        private void EnsureInitialized()
        {
            if (_spring != null)
            {
                return;
            }

            if (_target == null)
            {
                _target = transform;
            }

            _restPosition = _target.localPosition;
            _spring = new RecoilSpring(_maxOffset, _recoverySpeed);
        }

        private void ApplyOffset()
        {
            _target.localPosition = _restPosition - (_target.localRotation * Vector3.forward * _spring.Offset);
        }
    }
}

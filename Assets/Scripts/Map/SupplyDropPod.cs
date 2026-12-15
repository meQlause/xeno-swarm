using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public sealed class SupplyDropPod : MonoBehaviour
    {
        private static readonly int _openTrigger = Animator.StringToHash("Open");

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private Transform _weaponSocket;

        [SerializeField]
        private GameObject _beacon;

        [SerializeField]
        private float _dropHeight = 18f;

        [SerializeField]
        private float _dropDuration = 0.55f;

        [SerializeField]
        private float _pickupRadius = 2f;

        [SerializeField]
        private float _spinSpeed = 90f;

        private GameObject _weaponPreviewPrefab;
        private GameObject _previewInstance;
        private ISpawner _spawner;
        private Action<string> _onCollected;
        private float _dropElapsed;
        private bool _hasLanded;

        public event Action<Vector3> Landed;

        public bool IsAvailable { get; private set; }

        public Vector3 LandingPosition { get; private set; }

        public string WeaponId { get; private set; }

        public void Bind(ISpawner spawner) => _spawner = spawner;

        public void Launch(
            Vector3 landingPosition,
            string weaponId,
            GameObject weaponPreviewPrefab,
            Action<string> onCollected
        )
        {
            LandingPosition = landingPosition;
            WeaponId = weaponId;
            _weaponPreviewPrefab = weaponPreviewPrefab;
            _onCollected = onCollected;
            _dropElapsed = 0f;
            _hasLanded = false;
            IsAvailable = true;
            ClearPreview();
            SetBeaconActive(false);
            transform.position = landingPosition + (Vector3.up * _dropHeight);
            gameObject.SetActive(true);
        }

        public void Tick(Vector3 playerPosition)
        {
            if (!IsAvailable || !_hasLanded)
            {
                return;
            }

            var offset = playerPosition - LandingPosition;
            offset.y = 0f;
            if (offset.sqrMagnitude > _pickupRadius * _pickupRadius)
            {
                return;
            }

            Collect();
        }

        public void Withdraw()
        {
            IsAvailable = false;
            _onCollected = null;
            ClearPreview();
            SetBeaconActive(false);
            gameObject.SetActive(false);
        }

        private void Awake()
        {
            if (_animator == null)
            {
                _animator = GetComponentInChildren<Animator>();
            }
        }

        private void Update()
        {
            if (!IsAvailable)
            {
                return;
            }

            if (!_hasLanded)
            {
                AdvanceDrop(Time.deltaTime);
                return;
            }

            if (_previewInstance != null)
            {
                _previewInstance.transform.Rotate(Vector3.up, _spinSpeed * Time.deltaTime, Space.World);
            }
        }

        private void AdvanceDrop(float deltaTime)
        {
            _dropElapsed += deltaTime;
            var progress = _dropDuration > 0f ? Mathf.Clamp01(_dropElapsed / _dropDuration) : 1f;
            var eased = progress * progress;
            var start = LandingPosition + (Vector3.up * _dropHeight);
            transform.position = Vector3.Lerp(start, LandingPosition, eased);
            if (progress >= 1f)
            {
                Land();
            }
        }

        private void Land()
        {
            _hasLanded = true;
            transform.position = LandingPosition;
            if (_animator != null)
            {
                _animator.SetTrigger(_openTrigger);
            }

            SetBeaconActive(true);
            SpawnPreview();
            Landed?.Invoke(LandingPosition);
        }

        private void Collect()
        {
            var callback = _onCollected;
            Withdraw();
            callback?.Invoke(WeaponId);
        }

        private void SpawnPreview()
        {
            if (_weaponPreviewPrefab == null)
            {
                return;
            }

            var parent = _weaponSocket != null ? _weaponSocket : transform;
            _previewInstance = _spawner.Spawn(_weaponPreviewPrefab);
            _previewInstance.transform.SetParent(parent, false);
            _previewInstance.transform.localPosition = _weaponSocket != null ? Vector3.zero : new Vector3(0f, 0.9f, 0f);
            _previewInstance.transform.localRotation = Quaternion.identity;
        }

        private void ClearPreview()
        {
            if (_previewInstance == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(_previewInstance);
            }
            else
            {
                DestroyImmediate(_previewInstance);
            }

            _previewInstance = null;
        }

        private void SetBeaconActive(bool isActive)
        {
            if (_beacon != null)
            {
                _beacon.SetActive(isActive);
            }
        }
    }
}

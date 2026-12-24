using UnityEngine;

namespace ALS.Weapons
{
    public class WeaponAnimator : MonoBehaviour
    {
        private static readonly int _fireHash = Animator.StringToHash("Fire");
        private static readonly int _reloadHash = Animator.StringToHash("Reload");
        private static readonly int _isChargingHash = Animator.StringToHash("IsCharging");
        private static readonly int _isSpinningHash = Animator.StringToHash("IsSpinning");
        private static readonly int _isOverheatedHash = Animator.StringToHash("IsOverheated");

        [SerializeField]
        private Animator _animator;

        private bool _hasFire;
        private bool _hasReload;
        private bool _hasCharging;
        private bool _hasSpinning;
        private bool _hasOverheated;
        private float _reloadClipSeconds;

        public void PlayFire()
        {
            if (IsReady(_hasFire))
            {
                _animator.speed = 1f;
                _animator.SetTrigger(_fireHash);
            }
        }

        public void PlayReload(float seconds)
        {
            if (IsReady(_hasReload))
            {
                _animator.speed = ReloadClipRules.Speed(_reloadClipSeconds, seconds);
                _animator.SetTrigger(_reloadHash);
            }
        }

        public void SetCharging(bool isCharging)
        {
            if (IsReady(_hasCharging))
            {
                _animator.speed = isCharging ? 1f : _animator.speed;
                _animator.SetBool(_isChargingHash, isCharging);
            }
        }

        public void SetSpinning(bool isSpinning)
        {
            if (IsReady(_hasSpinning))
            {
                _animator.speed = isSpinning ? 1f : _animator.speed;
                _animator.SetBool(_isSpinningHash, isSpinning);
            }
        }

        public void SetOverheated(bool isOverheated)
        {
            if (IsReady(_hasOverheated))
            {
                _animator.SetBool(_isOverheatedHash, isOverheated);
            }
        }

        private void Awake()
        {
            if (_animator == null)
            {
                _animator = GetComponent<Animator>();
            }

            CacheParameters();
        }

        private bool IsReady(bool hasParameter)
        {
            return hasParameter && _animator != null && _animator.isActiveAndEnabled;
        }

        private void CacheParameters()
        {
            if (_animator == null || _animator.runtimeAnimatorController == null)
            {
                return;
            }

            var count = _animator.parameterCount;
            for (var index = 0; index < count; index++)
            {
                MarkParameter(_animator.GetParameter(index).nameHash);
            }

            _reloadClipSeconds = ReloadClipRules.FindSeconds(_animator.runtimeAnimatorController.animationClips);
        }

        private void MarkParameter(int nameHash)
        {
            if (nameHash == _fireHash)
            {
                _hasFire = true;
                return;
            }

            if (nameHash == _reloadHash)
            {
                _hasReload = true;
                return;
            }

            if (nameHash == _isChargingHash)
            {
                _hasCharging = true;
                return;
            }

            if (nameHash == _isSpinningHash)
            {
                _hasSpinning = true;
                return;
            }

            if (nameHash == _isOverheatedHash)
            {
                _hasOverheated = true;
            }
        }
    }
}

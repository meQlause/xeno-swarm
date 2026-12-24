using UnityEngine;

namespace ALS.Weapons
{
    public class HeavyModels : MonoBehaviour
    {
        [SerializeField]
        private HeavyModelEntry[] _models;

        [SerializeField]
        private GameObject[] _pistolParts;

        [SerializeField]
        private WeaponAnimator _pistolAnimator;

        [SerializeField]
        private WeaponRecoilRig _recoil;

        private WeaponAnimator[] _heavyAnimators;

        public WeaponAnimator ActiveAnimator { get; private set; }

        public WeaponRecoilRig Recoil => _recoil;

        public GameObject Find(string weaponId)
        {
            foreach (var entry in _models)
            {
                if (entry.WeaponId == weaponId)
                {
                    return entry.Model;
                }
            }

            return null;
        }

        public void Show(string weaponId)
        {
            EnsureCached();
            var isHeavy = weaponId.Length > 0;
            SetPistolVisible(!isHeavy);
            ActiveAnimator = isHeavy ? null : _pistolAnimator;
            for (var index = 0; index < _models.Length; index++)
            {
                var isMatch = _models[index].WeaponId == weaponId;
                _models[index].Model.SetActive(isMatch);
                if (isMatch)
                {
                    ActiveAnimator = _heavyAnimators[index];
                }
            }

            if (_recoil != null)
            {
                _recoil.ResetOffset();
            }
        }

        private void Awake()
        {
            EnsureCached();
        }

        private void SetPistolVisible(bool isVisible)
        {
            if (_pistolParts == null)
            {
                return;
            }

            foreach (var part in _pistolParts)
            {
                part.SetActive(isVisible);
            }
        }

        private void EnsureCached()
        {
            if (_heavyAnimators != null)
            {
                return;
            }

            if (_recoil == null)
            {
                _recoil = GetComponent<WeaponRecoilRig>();
            }

            CachePistolAnimator();
            var count = _models != null ? _models.Length : 0;
            _heavyAnimators = new WeaponAnimator[count];
            for (var index = 0; index < count; index++)
            {
                var model = _models[index].Model;
                _heavyAnimators[index] = model != null ? model.GetComponentInChildren<WeaponAnimator>(true) : null;
            }
        }

        private void CachePistolAnimator()
        {
            if (_pistolAnimator != null || _pistolParts == null)
            {
                return;
            }

            foreach (var part in _pistolParts)
            {
                if (part != null && part.TryGetComponent<WeaponAnimator>(out var animator))
                {
                    _pistolAnimator = animator;
                    return;
                }
            }
        }
    }
}

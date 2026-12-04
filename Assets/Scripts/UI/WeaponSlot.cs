using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class WeaponSlot : MonoBehaviour
    {
        private const float BlinkAlpha = 0.3f;
        private const float BlinkSeconds = 0.15f;

        [SerializeField]
        private Button _button;

        [SerializeField]
        private Image _frame;

        [SerializeField]
        private Image _icon;

        [SerializeField]
        private Image _cooldown;

        [SerializeField]
        private Image _lockIcon;

        [SerializeField]
        private Sprite _normalFrame;

        [SerializeField]
        private Sprite _selectedFrame;

        [SerializeField]
        private Sprite _lockedFrame;

        private Tween _blink;

        public event Action Clicked;

        public bool IsLocked => _lockIcon.gameObject.activeSelf;

        public void Highlight(bool isSelected)
        {
            if (!IsLocked)
            {
                _frame.sprite = isSelected ? _selectedFrame : _normalFrame;
            }
        }

        public void Punch()
        {
            transform.DOComplete();
            transform.DOPunchScale(Vector3.one * 0.2f, 0.25f, 8).SetUpdate(true);
        }

        public void SetLocked(bool isLocked)
        {
            _lockIcon.gameObject.SetActive(isLocked);
            _frame.sprite = isLocked ? _lockedFrame : _normalFrame;
            _icon.color = isLocked ? new Color(1, 1, 1, 0.35f) : Color.white;
        }

        public void SetCooldown(float remaining01)
        {
            _cooldown.fillAmount = remaining01;
        }

        public void SetOverheated(bool isOverheated)
        {
            _blink?.Kill();
            _cooldown.color = isOverheated ? UiPalette.Overheat : UiPalette.Cooling;
            if (isOverheated)
            {
                _blink = _cooldown.DOFade(BlinkAlpha, BlinkSeconds).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            }
        }

        private void Awake()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke());
        }
    }
}

using DG.Tweening;
using UnityEngine;

namespace ALS.UI
{
    public class OverheatLabel : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup _group;

        [SerializeField]
        private float _blinkSeconds = 0.25f;

        [SerializeField]
        private float _dimAlpha = 0.3f;

        private Tween _blink;

        public void SetLocked(bool isLocked)
        {
            _blink?.Kill();
            _group.alpha = isLocked ? 1f : 0f;
            if (isLocked)
            {
                _blink = _group.DOFade(_dimAlpha, _blinkSeconds).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            }
        }

        private void OnDestroy()
        {
            _blink?.Kill();
        }
    }
}

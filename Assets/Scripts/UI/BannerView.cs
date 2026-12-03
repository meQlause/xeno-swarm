using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class BannerView : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup _group;

        [SerializeField]
        private TMP_Text _label;

        [SerializeField]
        private UiSound _sound;

        private RectTransform _rect;
        private Vector2 _restPosition;
        private Tween _tween;

        public void Show(string text)
        {
            gameObject.SetActive(true);
            _tween?.Kill();
            _label.text = text;
            _group.alpha = 0;
            _rect.anchoredPosition = _restPosition;
            _rect.localScale = Vector3.one * 1.8f;
            _tween = DOTween
                .Sequence()
                .SetUpdate(true)
                .Join(_group.DOFade(1, 0.12f))
                .Join(_rect.DOScale(1, 0.3f).SetEase(Ease.OutBack))
                .AppendInterval(1.3f)
                .Append(_rect.DOAnchorPosX(_restPosition.x + 1500, 0.35f).SetEase(Ease.InBack))
                .Join(_group.DOFade(0, 0.35f))
                .OnComplete(() => gameObject.SetActive(false));
            _sound.WaveStart();
        }

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _restPosition = _rect.anchoredPosition;
        }
    }
}

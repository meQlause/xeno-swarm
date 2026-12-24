using ALS.Core;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class BannerView : MonoBehaviour
    {
        private const float MinimumTitleSize = 34f;
        private const float KickerSize = 32f;
        private const float KickerHeight = 48f;
        private const float KickerPlace = 96f;
        private const float TitleDrop = -2f;
        private const float SidePadding = 205f;
        private const float EnterSeconds = 0.3f;
        private const float LeaveSeconds = 0.35f;
        private const float EnterScale = 1.6f;
        private const float LeaveShift = 1500f;

        private readonly BannerQueue _queue = new BannerQueue();

        [SerializeField]
        private CanvasGroup _group;

        [SerializeField]
        private TMP_Text _label;

        [SerializeField]
        private UiSound _sound;

        private RectTransform _rect;
        private TMP_Text _kicker;
        private Vector2 _restPosition;
        private Tween _tween;

        public void Show(string text)
        {
            _queue.Add(BannerMessage.Parse(text));
            if (_tween == null || !_tween.IsActive())
            {
                gameObject.SetActive(true);
                ShowNext();
            }
        }

        private void ShowNext()
        {
            if (!_queue.TryNext(out var message))
            {
                _tween = null;
                gameObject.SetActive(false);
                return;
            }

            var hasKicker = message.Kicker.Length > 0;
            _label.text = message.Title;
            _kicker.text = message.Kicker.ToUpperInvariant();
            _label.rectTransform.anchoredPosition = new Vector2(0f, hasKicker ? TitleDrop : 0f);
            Play(message.HoldSeconds(_queue.HasWaiting));
            if (!hasKicker)
            {
                _sound.WaveStart();
            }
        }

        private void Play(float holdSeconds)
        {
            _group.alpha = 0f;
            _rect.anchoredPosition = _restPosition;
            _rect.localScale = Vector3.one * EnterScale;
            _tween = DOTween
                .Sequence()
                .SetUpdate(true)
                .Join(_group.DOFade(1f, EnterSeconds * 0.5f))
                .Join(_rect.DOScale(1f, EnterSeconds).SetEase(Ease.OutBack))
                .AppendInterval(holdSeconds)
                .Append(_rect.DOAnchorPosX(_restPosition.x + LeaveShift, LeaveSeconds).SetEase(Ease.InBack))
                .Join(_group.DOFade(0f, LeaveSeconds))
                .OnComplete(ShowNext);
        }

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _restPosition = _rect.anchoredPosition;
            var title = _label.rectTransform;
            title.offsetMin = new Vector2(SidePadding, title.offsetMin.y);
            title.offsetMax = new Vector2(-SidePadding, title.offsetMax.y);
            TextFit.OneLine(_label, MinimumTitleSize);
            _kicker = SkinParts.Text("Kicker", transform, HudSkin.Load(), KickerSize);
            _kicker.alignment = TextAlignmentOptions.Center;
            _kicker.color = UiPalette.Cooling;
            var size = new Vector2(_rect.sizeDelta.x, KickerHeight);
            RuntimeUi.Place(_kicker.rectTransform, Vector2.one * 0.5f, size, new Vector2(0f, KickerPlace));
        }
    }
}

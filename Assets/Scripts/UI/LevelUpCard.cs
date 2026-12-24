using System;
using ALS.Core;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class LevelUpCard : MonoBehaviour
    {
        private const float MinimumTitleSize = 20f;

        [SerializeField]
        private Button _button;

        [SerializeField]
        private Image _frame;

        [SerializeField]
        private Image _glow;

        [SerializeField]
        private Image _icon;

        [SerializeField]
        private Image _shine;

        [SerializeField]
        private TMP_Text _title;

        [SerializeField]
        private TMP_Text _description;

        [SerializeField]
        private TMP_Text _rarity;

        private RectTransform _rect;
        private Vector2 _restPosition;

        public event Action Clicked;

        public void Present(CardData data, Sprite frame, int order, Action onLanded)
        {
            gameObject.SetActive(true);
            DOTween.Kill(_rect);
            Apply(data, frame);
            _button.interactable = false;
            _rect.anchoredPosition = _restPosition + (Vector2.down * 900);
            _rect.localScale = Vector3.one * 0.85f;
            float delay = 0.25f + (0.18f * order);
            DOTween
                .Sequence()
                .SetUpdate(true)
                .SetId(_rect)
                .AppendInterval(delay)
                .Append(_rect.DOAnchorPos(_restPosition, 0.5f).SetEase(Ease.OutBack, 1.4f))
                .Join(_rect.DOScale(1, 0.5f).SetEase(Ease.OutBack))
                .InsertCallback(delay + 0.3f, () => onLanded())
                .AppendCallback(() => Idle(data.Rarity));
        }

        public void Hide()
        {
            DOTween.Kill(transform);
            gameObject.SetActive(false);
        }

        public void Freeze()
        {
            DOTween.Kill(_rect);
            _button.interactable = false;
        }

        public Tween PunchPicked()
        {
            _rect.localScale = Vector3.one;
            return _rect.DOPunchScale(Vector3.one * 0.15f, 0.25f, 8);
        }

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _restPosition = _rect.anchoredPosition;
            TextFit.OneLine(_title, MinimumTitleSize);
            _button.onClick.AddListener(() => Clicked?.Invoke());
        }

        private void Apply(CardData data, Sprite frame)
        {
            var color = UiPalette.ForRarity(data.Rarity);
            _frame.sprite = frame;
            _icon.sprite = data.Icon;
            _title.text = data.Title.ToUpper();
            _description.text = data.Description;
            _rarity.text = data.Rarity.ToString().ToUpper();
            _rarity.color = color;
            _glow.color = new Color(color.r, color.g, color.b, 0.35f);
            _shine.color = new Color(1, 1, 1, 0.5f);
            _shine.rectTransform.anchoredPosition = new Vector2(-320, 0);
        }

        private void Idle(Rarity rarity)
        {
            _button.interactable = true;
            if (rarity >= Rarity.Epic)
            {
                _glow.DOFade(1, 0.8f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true).SetId(_rect);
            }

            DOTween
                .Sequence()
                .SetUpdate(true)
                .SetId(_rect)
                .Append(_shine.rectTransform.DOAnchorPosX(320, 0.7f).SetEase(Ease.InOutSine))
                .AppendInterval(2.2f)
                .SetLoops(-1);
        }
    }
}

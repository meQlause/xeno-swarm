using System;
using ALS.Core;
using DG.Tweening;
using UnityEngine;

namespace ALS.UI
{
    public class LevelUpPanel : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup _group;

        [SerializeField]
        private RectTransform _content;

        [SerializeField]
        private RectTransform _banner;

        [SerializeField]
        private LevelUpCard[] _cards;

        [SerializeField]
        private Sprite[] _cardFrames;

        [SerializeField]
        private UiSound _sound;

        private RectTransform _canvasRect;
        private Action<int> _onPicked;

        public void Show(CardData[] data, Action<int> onPicked)
        {
            _onPicked = onPicked;
            gameObject.SetActive(true);
            _content.localScale = Vector3.one * Mathf.Min(1, _canvasRect.rect.height / 1080f);
            _group.DOKill();
            _group.alpha = 0;
            _group.DOFade(1, 0.2f).SetUpdate(true);
            _banner.DOComplete();
            _banner.DOPunchScale(Vector3.one * 0.25f, 0.4f, 6).SetUpdate(true);
            _sound.LevelUp();
            for (int index = 0; index < _cards.Length; index++)
            {
                PresentCard(index, data);
            }
        }

        public void Pick(int index)
        {
            foreach (var card in _cards)
            {
                card.Freeze();
            }

            _sound.Confirm();
            DOTween
                .Sequence()
                .SetUpdate(true)
                .Append(_cards[index].PunchPicked())
                .Append(_group.DOFade(0, 0.2f))
                .OnComplete(() => Finish(index));
        }

        private void Awake()
        {
            _canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
            for (int index = 0; index < _cards.Length; index++)
            {
                Bind(index);
            }
        }

        private void Bind(int index)
        {
            _cards[index].Clicked += () => Pick(index);
        }

        private void PresentCard(int index, CardData[] data)
        {
            if (index >= data.Length)
            {
                _cards[index].Hide();
                return;
            }

            _cards[index].Present(data[index], _cardFrames[(int)data[index].Rarity], index, _sound.Slam);
        }

        private void Finish(int index)
        {
            gameObject.SetActive(false);
            _onPicked?.Invoke(index);
        }
    }
}

using DG.Tweening;
using UnityEngine;

namespace ALS.UI
{
    public class PopPanel : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup _group;

        [SerializeField]
        private Transform _panel;

        public void Show()
        {
            gameObject.SetActive(true);
            _group.alpha = 0;
            _group.DOFade(1, 0.2f).SetUpdate(true);
            _panel.localScale = Vector3.one * 0.85f;
            _panel.DOScale(1, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void Hide()
        {
            _group.DOFade(0, 0.15f).SetUpdate(true).OnComplete(() => gameObject.SetActive(false));
        }
    }
}

using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class BossBar : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup _group;

        [SerializeField]
        private TMP_Text _title;

        [SerializeField]
        private TrailBar _bar;

        private RectTransform _rect;
        private Vector2 _restPosition;

        public void Show(string bossTitle)
        {
            gameObject.SetActive(true);
            _title.text = bossTitle;
            _bar.Snap(1);
            _group.DOKill();
            _group.alpha = 0;
            _group.DOFade(1, 0.3f).SetUpdate(true);
            _rect.anchoredPosition = _restPosition + (Vector2.up * 60);
            _rect.DOAnchorPos(_restPosition, 0.4f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void SetHealth(float value01)
        {
            _bar.Set(value01);
        }

        public void Hide()
        {
            _group.DOKill();
            _group.DOFade(0, 0.3f).SetUpdate(true).OnComplete(() => gameObject.SetActive(false));
        }

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _restPosition = _rect.anchoredPosition;
        }
    }
}

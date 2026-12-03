using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.UI
{
    public class DamageNumbers : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _prefab;

        private RectTransform _root;
        private ObjectPool<TMP_Text> _pool;

        public void Show(Vector3 worldPosition, int amount, bool isCrit)
        {
            var mainCamera = Camera.main;
            if (!mainCamera)
            {
                return;
            }

            var screen = mainCamera.WorldToScreenPoint(worldPosition);
            if (screen.z < 0)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, screen, null, out var point);
            point.x += Random.Range(-30f, 30f);
            var label = _pool.Get();
            label.text = amount.ToString();
            label.fontSize = isCrit ? 76 : 46;
            label.color = isCrit ? UiPalette.Crit : UiPalette.Normal;
            Animate(label, point, isCrit ? 1.25f : 1);
        }

        private static void GetLabel(TMP_Text label)
        {
            label.gameObject.SetActive(true);
        }

        private static void ReleaseLabel(TMP_Text label)
        {
            label.gameObject.SetActive(false);
        }

        private static void DestroyLabel(TMP_Text label)
        {
            Destroy(label.gameObject);
        }

        private void Awake()
        {
            _root = (RectTransform)transform;
            _pool = new ObjectPool<TMP_Text>(CreateLabel, GetLabel, ReleaseLabel, DestroyLabel);
        }

        private void Animate(TMP_Text label, Vector2 point, float scale)
        {
            var rect = (RectTransform)label.transform;
            rect.anchoredPosition = point;
            rect.localScale = Vector3.zero;
            DOTween
                .Sequence()
                .SetUpdate(true)
                .Append(rect.DOScale(scale, 0.15f).SetEase(Ease.OutBack))
                .Join(rect.DOAnchorPosY(point.y + 130, 0.9f).SetEase(Ease.OutCubic))
                .Insert(0.5f, label.DOFade(0, 0.4f))
                .OnComplete(() => _pool.Release(label));
        }

        private TMP_Text CreateLabel()
        {
            return Instantiate(_prefab, _root);
        }
    }
}

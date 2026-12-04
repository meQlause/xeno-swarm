using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ScreenFade : MonoBehaviour
    {
        private const int SortingOrder = 1000;

        private CanvasGroup _group;

        public static ScreenFade Create()
        {
            var root = new GameObject("ScreenFade", typeof(Canvas), typeof(CanvasGroup));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            var overlay = new GameObject("Black", typeof(RectTransform), typeof(Image));
            overlay.transform.SetParent(root.transform, false);
            var rect = overlay.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            overlay.GetComponent<Image>().color = Color.black;
            var fade = root.AddComponent<ScreenFade>();
            fade._group = root.GetComponent<CanvasGroup>();
            fade._group.blocksRaycasts = false;
            fade._group.alpha = 1f;
            return fade;
        }

        public YieldInstruction FadeTo(float alpha, float seconds)
        {
            return _group.DOFade(alpha, seconds).SetUpdate(true).WaitForCompletion();
        }
    }
}

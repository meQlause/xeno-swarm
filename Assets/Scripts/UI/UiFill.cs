using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public static class UiFill
    {
        public static float Get(Image image)
        {
            return image.rectTransform.anchorMax.x;
        }

        public static void Set(Image image, float value01)
        {
            image.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(value01), 1);
        }

        public static Tween Animate(Image image, float value01, float duration)
        {
            return DOTween
                .To(() => Get(image), val => Set(image, val), Mathf.Clamp01(value01), duration)
                .SetUpdate(true);
        }
    }
}

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class TrailBar : MonoBehaviour
    {
        [SerializeField]
        private Image _fill;

        [SerializeField]
        private Image _chip;

        private Tween _chipTween;

        public Image Fill => _fill;

        public void Snap(float value01)
        {
            _chipTween?.Kill();
            UiFill.Set(_fill, value01);
            UiFill.Set(_chip, value01);
        }

        public void Set(float value01)
        {
            UiFill.Set(_fill, value01);
            _chipTween?.Kill();
            if (value01 >= UiFill.Get(_chip))
            {
                UiFill.Set(_chip, value01);
                return;
            }

            _chipTween = UiFill.Animate(_chip, value01, 0.5f).SetDelay(0.45f).SetEase(Ease.OutCubic);
        }
    }
}

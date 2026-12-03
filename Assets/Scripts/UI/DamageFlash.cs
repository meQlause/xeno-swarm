using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class DamageFlash : MonoBehaviour
    {
        [SerializeField]
        private Image _vignette;

        [SerializeField]
        private RectTransform _punchTarget;

        public void Play()
        {
            _vignette.DOKill();
            _vignette.color = Color.white;
            _vignette.DOFade(0, 0.5f).SetUpdate(true);
            _punchTarget.DOComplete();
            _punchTarget.DOPunchScale(Vector3.one * 0.06f, 0.25f, 10).SetUpdate(true);
        }
    }
}

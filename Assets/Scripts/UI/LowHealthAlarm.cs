using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class LowHealthAlarm : MonoBehaviour
    {
        [SerializeField]
        private Image _vignette;

        [SerializeField]
        private AudioSource _heartbeat;

        private bool _isRaised;
        private Tween _pulse;

        public void SetRaised(bool isRaised)
        {
            if (isRaised == _isRaised)
            {
                return;
            }

            _isRaised = isRaised;
            _pulse?.Kill();
            if (isRaised)
            {
                Raise();
            }
            else
            {
                Lower();
            }
        }

        private void Raise()
        {
            _vignette.color = new Color(1, 1, 1, 0.25f);
            _pulse = _vignette.DOFade(0.9f, 0.45f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            _heartbeat.Play();
        }

        private void Lower()
        {
            _pulse = _vignette.DOFade(0, 0.3f).SetUpdate(true);
            _heartbeat.Stop();
        }
    }
}

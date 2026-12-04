using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ExperienceBar : MonoBehaviour
    {
        [SerializeField]
        private Image _fill;

        [SerializeField]
        private TMP_Text _levelLabel;

        private int _level;
        private Tween _fillTween;

        public void Hide()
        {
            _levelLabel.gameObject.SetActive(false);
            gameObject.SetActive(false);
        }

        public void SetExperience(float value01, int level)
        {
            _levelLabel.text = "LV " + level;
            if (level != _level)
            {
                _levelLabel.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f).SetUpdate(true);
            }

            _level = level;
            _fillTween?.Kill();
            _fillTween = UiFill.Animate(_fill, value01, 0.3f);
        }
    }
}

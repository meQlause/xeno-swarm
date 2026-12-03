using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class HealthBar : MonoBehaviour
    {
        private const float LowRatio = 0.3f;

        [SerializeField]
        private TrailBar _bar;

        [SerializeField]
        private TMP_Text _label;

        [SerializeField]
        private DamageFlash _flash;

        [SerializeField]
        private LowHealthAlarm _alarm;

        private float _ratio = 1;

        public void SetHealth(int current, int max)
        {
            float ratio = max > 0 ? Mathf.Clamp01((float)current / max) : 0;
            _label.text = current + "/" + max;
            _bar.Fill.color = Color.HSVToRGB(0.4f * Mathf.InverseLerp(0.1f, 0.6f, ratio), 0.85f, 1f);
            if (ratio < _ratio)
            {
                _flash.Play();
            }

            _bar.Set(ratio);
            _ratio = ratio;
            _alarm.SetRaised(ratio > 0 && ratio < LowRatio);
        }
    }
}

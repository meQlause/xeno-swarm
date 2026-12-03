using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class WaveLabel : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _label;

        public void SetWave(int wave)
        {
            _label.text = "WAVE " + wave;
            _label.transform.DOComplete();
            _label.transform.DOPunchScale(Vector3.one * 0.25f, 0.35f).SetUpdate(true);
        }
    }
}

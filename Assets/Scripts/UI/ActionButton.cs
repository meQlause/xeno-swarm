using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ActionButton : MonoBehaviour
    {
        [SerializeField]
        private Image _ring;

        public void SetFill(float fill)
        {
            _ring.fillAmount = fill;
        }
    }
}

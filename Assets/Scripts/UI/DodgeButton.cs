using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class DodgeButton : MonoBehaviour
    {
        [SerializeField]
        private Image _ring;

        public void SetCooldown(float remaining)
        {
            _ring.fillAmount = remaining;
        }
    }
}

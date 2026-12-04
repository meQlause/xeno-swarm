using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class HeavyHudView : MonoBehaviour
    {
        [SerializeField]
        private GameObject _group;

        [SerializeField]
        private Button _swap;

        [SerializeField]
        private TMP_Text _ammo;

        [SerializeField]
        private TMP_Text _status;

        [SerializeField]
        private GameObject _chargeRoot;

        [SerializeField]
        private Image _charge;

        public event Action SwapPressed;

        public void SetVisible(bool isVisible)
        {
            _group.SetActive(isVisible);
        }

        public void SetAmmo(int magazine, int reserve)
        {
            _ammo.text = magazine + " / " + reserve;
        }

        public void SetStatus(string text)
        {
            _status.text = text;
        }

        public void ShowCharge(bool isVisible)
        {
            _chargeRoot.SetActive(isVisible);
        }

        public void SetCharge(float fill)
        {
            _charge.fillAmount = fill;
        }

        private void Awake()
        {
            _swap.onClick.AddListener(() => SwapPressed?.Invoke());
        }
    }
}

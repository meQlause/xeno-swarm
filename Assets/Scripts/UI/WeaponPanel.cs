using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class WeaponPanel : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _info;

        [SerializeField]
        private Button _action;

        [SerializeField]
        private TMP_Text _actionLabel;

        public event Action ActionPressed;

        public void Show(WeaponPanelData data)
        {
            _info.text = string.IsNullOrEmpty(data.Category) ? data.Info : data.Category + "\n" + data.Info;
            _action.gameObject.SetActive(data.IsActionVisible);
            _action.interactable = data.IsActionEnabled;
            _actionLabel.text = data.ActionLabel;
        }

        private void Awake()
        {
            _action.onClick.AddListener(() => ActionPressed?.Invoke());
        }
    }
}

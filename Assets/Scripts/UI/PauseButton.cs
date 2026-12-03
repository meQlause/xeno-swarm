using System;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class PauseButton : MonoBehaviour
    {
        [SerializeField]
        private Button _button;

        [SerializeField]
        private PauseMenu _menu;

        public event Action Pressed;

        private void Awake()
        {
            _button.onClick.AddListener(OnPressed);
        }

        private void OnPressed()
        {
            _menu.Show();
            Pressed?.Invoke();
        }
    }
}

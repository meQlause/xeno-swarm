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

        private bool _isOnline;

        public event Action Pressed;

        private bool CanPause => _button.IsInteractable() && !_menu.gameObject.activeSelf;

        public void EnterCoop() => _isOnline = true;

        private void Awake()
        {
            _button.onClick.AddListener(OnPressed);
            _button.targetGraphic.color = Color.clear;
            var look = new ButtonLook(ButtonGlyph.Pause, UiPalette.Cooling);
            ActionButton.Create((RectTransform)transform, look);
            BackKey.Attach(gameObject, () => CanPause, OnPressed);
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused && !_isOnline && CanPause)
            {
                OnPressed();
            }
        }

        private void OnPressed()
        {
            _menu.Show();
            Pressed?.Invoke();
        }
    }
}

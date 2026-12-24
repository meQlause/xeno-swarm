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
            _button.targetGraphic.color = Color.clear;
            var look = new ButtonLook(ButtonGlyph.Pause, UiPalette.Cooling);
            ActionButton.Create((RectTransform)transform, look);
        }

        private void OnPressed()
        {
            _menu.Show();
            Pressed?.Invoke();
        }
    }
}

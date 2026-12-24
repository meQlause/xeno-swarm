using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class HudSkin : ScriptableObject
    {
        private const string ResourceName = "HudSkin";

        [SerializeField]
        private TMP_FontAsset _titleFont;

        [SerializeField]
        private Material _titleMaterial;

        [SerializeField]
        private TMP_FontAsset _bodyFont;

        [SerializeField]
        private Material _bodyMaterial;

        [SerializeField]
        private Sprite _panel;

        [SerializeField]
        private Sprite _plate;

        [SerializeField]
        private Sprite _button;

        [SerializeField]
        private Sprite _buttonPressed;

        public Sprite Panel => _panel;

        public Sprite Plate => _plate;

        public Sprite Button => _button;

        public Sprite ButtonPressed => _buttonPressed;

        public static HudSkin Load() => Resources.Load<HudSkin>(ResourceName);

        public void AsTitle(TMP_Text label)
        {
            label.font = _titleFont;
            label.fontSharedMaterial = _titleMaterial;
        }

        public void AsBody(TMP_Text label)
        {
            label.font = _bodyFont;
            label.fontSharedMaterial = _bodyMaterial;
        }
    }
}

using System;
using UnityEngine;

namespace ALS.UI
{
    [Serializable]
    public class ButtonLook
    {
        [SerializeField]
        private ButtonGlyph _glyph;

        [SerializeField]
        private Color _accent;

        public ButtonLook(ButtonGlyph glyph, Color accent)
        {
            _glyph = glyph;
            _accent = accent;
        }

        public ButtonGlyph Glyph => _glyph;

        public Color Accent => _accent;
    }
}

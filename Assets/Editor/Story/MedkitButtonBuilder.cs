using ALS.UI;
using UnityEngine;

namespace ALS.Editor
{
    public static class MedkitButtonBuilder
    {
        private static readonly Color _accent = new Color(0.36f, 1f, 0.48f, 1f);
        private static readonly Vector2 _size = new Vector2(92f, 92f);
        private static readonly Vector2 _position = new Vector2(-510f, 165f);

        public static void Add(StoryHudView hud)
        {
            var button = UiFactory.Button("Medkit", hud.transform, string.Empty, _size);
            var area = new Rect(_position, _size);
            var action = HudLayoutBuilder.ConfigureCircleButton(button, area, ButtonGlyph.Medkit, _accent);
            UiFactory.Wire(hud, "_medkit", button);
            UiFactory.Wire(hud, "_medkitRing", action);
        }
    }
}

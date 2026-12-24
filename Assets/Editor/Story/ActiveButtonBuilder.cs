using ALS.UI;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class ActiveButtonBuilder
    {
        private const string IconFolder = "Assets/UI/Sprites/HUD/";
        private static readonly Color _accent = new Color(0.78f, 0.42f, 1f, 1f);
        private static readonly Vector2 _size = new Vector2(96f, 96f);
        private static readonly Vector2 _position = new Vector2(-505f, 270f);

        public static void Add(StoryHudView hud)
        {
            var button = UiFactory.Button("Active", hud.transform, string.Empty, _size);
            var area = new Rect(_position, _size);
            var action = HudLayoutBuilder.ConfigureCircleButton(button, area, ButtonGlyph.None, _accent);
            UiFactory.Wire(hud, "_active", button);
            UiFactory.Wire(hud, "_activeRing", action);
            UiFactory.Wire(hud, "_shockwaveIcon", Icon("Skill_Shockwave"));
            UiFactory.Wire(hud, "_echoIcon", Icon("Skill_Echo"));
            button.gameObject.SetActive(false);
        }

        private static Sprite Icon(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(IconFolder + name + ".png");
        }
    }
}

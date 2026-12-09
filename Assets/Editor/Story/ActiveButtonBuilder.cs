using ALS.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class ActiveButtonBuilder
    {
        private const string IconFolder = "Assets/UI/Sprites/HUD/";
        private static readonly Vector2 _size = new Vector2(96f, 96f);
        private static readonly Vector2 _position = new Vector2(-505f, 270f);

        public static void Add(StoryHudView hud)
        {
            var button = UiFactory.Button("Active", hud.transform, "USE", _size);
            var action = HudLayoutBuilder.ConfigureCircleButton(button, _size, _position);
            UiFactory.Wire(hud, "_active", button);
            UiFactory.Wire(hud, "_activeRing", action);
            AddIcon(hud, button);
            button.gameObject.SetActive(false);
        }

        public static void AddIcon(StoryHudView hud, Button button)
        {
            button.GetComponentInChildren<TMPro.TMP_Text>().text = string.Empty;
            var icon = UiFactory.Flat("Icon", button.transform, Color.white);
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            UiFactory.Stretch(icon.rectTransform, new Vector2(14f, 14f), new Vector2(-14f, -14f));
            UiFactory.Wire(hud, "_activeIcon", icon);
            UiFactory.Wire(hud, "_shockwaveIcon", Icon("Skill_Shockwave"));
            UiFactory.Wire(hud, "_echoIcon", Icon("Skill_Echo"));
        }

        private static Sprite Icon(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(IconFolder + name + ".png");
        }
    }
}

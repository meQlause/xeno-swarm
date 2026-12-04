using ALS.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class ActiveButtonBuilder
    {
        private const string RingPath = "Assets/UI/Sprites/Frames/UI_WeaponSlot_Normal.png";
        private static readonly Vector2 _size = new Vector2(120f, 120f);
        private static readonly Vector2 _position = new Vector2(-525f, 455f);

        public static void Add(StoryHudView hud)
        {
            var button = UiFactory.Button("Active", hud.transform, "USE", _size);
            var rect = button.GetComponent<RectTransform>();
            UiFactory.Place(rect, new Vector2(1f, 0f), _size, _position);
            rect.pivot = new Vector2(0.5f, 0.5f);
            var ring = UiFactory.Flat("Ring", button.transform, new Color(1f, 1f, 1f, 0.55f));
            ring.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(RingPath);
            ring.type = Image.Type.Filled;
            ring.fillMethod = Image.FillMethod.Radial360;
            ring.fillAmount = 0f;
            ring.raycastTarget = false;
            UiFactory.Stretch(ring.rectTransform, Vector2.zero, Vector2.zero);
            var action = button.gameObject.AddComponent<ActionButton>();
            UiFactory.Wire(action, "_ring", ring);
            UiFactory.Wire(hud, "_active", button);
            UiFactory.Wire(hud, "_activeRing", action);
            button.gameObject.SetActive(false);
        }
    }
}

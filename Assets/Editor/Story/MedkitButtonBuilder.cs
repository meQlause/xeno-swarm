using ALS.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class MedkitButtonBuilder
    {
        private const string RingPath = "Assets/UI/Sprites/Frames/UI_WeaponSlot_Normal.png";
        private const string IconPath = "Assets/UI/Sprites/HUD/UI_Icon_Heart.png";
        private static readonly Vector2 _size = new Vector2(120f, 120f);
        private static readonly Vector2 _position = new Vector2(-675f, 455f);

        public static void Add(StoryHudView hud)
        {
            var button = UiFactory.Button("Medkit", hud.transform, string.Empty, _size);
            var rect = button.GetComponent<RectTransform>();
            UiFactory.Place(rect, new Vector2(1f, 0f), _size, _position);
            rect.pivot = new Vector2(0.5f, 0.5f);
            var icon = UiFactory.Flat("Icon", button.transform, new Color(1f, 0.35f, 0.35f));
            icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(IconPath);
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            UiFactory.Stretch(icon.rectTransform, new Vector2(24f, 24f), new Vector2(-24f, -24f));
            var ring = BuildRing(button.transform);
            var action = button.gameObject.AddComponent<ActionButton>();
            UiFactory.Wire(action, "_ring", ring);
            var count = UiFactory.Label("Count", button.transform, "0", 44f);
            UiFactory.Place(count.rectTransform, new Vector2(1f, 0f), new Vector2(60f, 50f), new Vector2(10f, -10f));
            UiFactory.Wire(hud, "_medkit", button);
            UiFactory.Wire(hud, "_medkitRing", action);
            UiFactory.Wire(hud, "_medkitCount", count);
        }

        private static Image BuildRing(Transform parent)
        {
            var ring = UiFactory.Flat("Ring", parent, new Color(1f, 1f, 1f, 0.55f));
            ring.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(RingPath);
            ring.type = Image.Type.Filled;
            ring.fillMethod = Image.FillMethod.Radial360;
            ring.fillAmount = 0f;
            ring.raycastTarget = false;
            UiFactory.Stretch(ring.rectTransform, Vector2.zero, Vector2.zero);
            return ring;
        }
    }
}

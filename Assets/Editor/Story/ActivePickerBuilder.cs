using ALS.UI;
using UnityEngine;

namespace ALS.Editor
{
    public static class ActivePickerBuilder
    {
        private static readonly Vector2 _size = new Vector2(520f, 150f);
        private static readonly Vector2 _buttonSize = new Vector2(240f, 70f);
        private static readonly string[] _titles = { "SHOCKWAVE", "ECHO" };

        public static void Add(SkillTreeScreen screen, Transform page)
        {
            var panel = UiFactory.Panel("ActivePicker", page, new Color(0.08f, 0.14f, 0.16f, 0.95f)).rectTransform;
            UiFactory.Place(panel, Vector2.one, _size, new Vector2(-10f, -10f));
            var label = UiFactory.Label("Caption", panel, "ACTIVE SKILL", 34f);
            UiFactory.Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(480f, 50f), new Vector2(0f, -8f));
            var buttons = new Object[_titles.Length];
            for (var index = 0; index < _titles.Length; index++)
            {
                var button = UiFactory.Button(_titles[index], panel, _titles[index], _buttonSize);
                var anchor = new Vector2(index == 0 ? 0f : 1f, 0f);
                var inset = index == 0 ? 15f : -15f;
                UiFactory.Place(button.GetComponent<RectTransform>(), anchor, _buttonSize, new Vector2(inset, 12f));
                buttons[index] = button;
            }

            var picker = panel.gameObject.AddComponent<ActiveSkillPicker>();
            UiFactory.WireAll(picker, "_options", buttons);
            UiFactory.Wire(screen, "_activePicker", picker);
            panel.gameObject.SetActive(false);
        }
    }
}

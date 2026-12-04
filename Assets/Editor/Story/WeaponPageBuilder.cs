using ALS.UI;
using TMPro;
using UnityEngine;

namespace ALS.Editor
{
    public static class WeaponPageBuilder
    {
        public const float SelectorHeight = 90f;
        private const int OptionCount = 6;
        private const float PanelTop = 560f;
        private static readonly Vector2 _optionSize = new Vector2(250f, 80f);
        private static readonly Vector2 _panelSize = new Vector2(1500f, 280f);

        public static void Add(UpgradePage page, Transform root)
        {
            AddSelector(page, root);
            AddPanel(page, root);
        }

        private static void AddSelector(UpgradePage page, Transform root)
        {
            var strip = UiFactory.Rect("WeaponSelector", root);
            UiFactory.Place(strip, new Vector2(0.5f, 1f), new Vector2(1550f, SelectorHeight), new Vector2(0f, -5f));
            var buttons = new Object[OptionCount];
            var labels = new Object[OptionCount];
            for (var index = 0; index < OptionCount; index++)
            {
                var button = UiFactory.Button("Option" + index, strip, "WEAPON", _optionSize);
                var offset = new Vector2(index * (_optionSize.x + 10f), -5f);
                UiFactory.Place(button.GetComponent<RectTransform>(), new Vector2(0f, 1f), _optionSize, offset);
                var label = button.GetComponentInChildren<TMP_Text>();
                label.enableAutoSizing = true;
                label.fontSizeMin = 18f;
                label.fontSizeMax = 32f;
                buttons[index] = button;
                labels[index] = label;
            }

            var selector = strip.gameObject.AddComponent<WeaponSelector>();
            UiFactory.WireAll(selector, "_options", buttons);
            UiFactory.WireAll(selector, "_labels", labels);
            UiFactory.Wire(page, "_selector", selector);
        }

        private static void AddPanel(UpgradePage page, Transform root)
        {
            var panel = UiFactory.Panel("WeaponPanel", root, new Color(0.08f, 0.14f, 0.16f, 1f)).rectTransform;
            UiFactory.Place(panel, new Vector2(0.5f, 1f), _panelSize, new Vector2(0f, -PanelTop));
            var info = UiFactory.Label("Info", panel, "INFO", 34f);
            UiFactory.Place(info.rectTransform, new Vector2(0f, 0.5f), new Vector2(1100f, 250f), new Vector2(20f, 0f));
            info.alignment = TextAlignmentOptions.TopLeft;
            var action = UiFactory.Button("Action", panel, "BUY", new Vector2(320f, 100f));
            UiFactory.Place(
                action.GetComponent<RectTransform>(),
                new Vector2(1f, 0.5f),
                new Vector2(320f, 100f),
                new Vector2(-20f, 0f)
            );
            var weaponPanel = panel.gameObject.AddComponent<WeaponPanel>();
            UiFactory.Wire(weaponPanel, "_info", info);
            UiFactory.Wire(weaponPanel, "_action", action);
            UiFactory.Wire(weaponPanel, "_actionLabel", action.GetComponentInChildren<TMP_Text>());
            UiFactory.Wire(page, "_panel", weaponPanel);
        }
    }
}

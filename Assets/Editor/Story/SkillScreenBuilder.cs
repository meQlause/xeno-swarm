using ALS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class SkillScreenBuilder
    {
        private static readonly Color _panelColor = new Color(0.04f, 0.08f, 0.09f, 0.97f);

        public static SkillTreeScreen Build(Transform parent)
        {
            var rect = UiFactory.Rect("SkillTreeScreen", parent);
            UiFactory.Stretch(rect, Vector2.zero, Vector2.zero);
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            UiFactory.Stretch(
                UiFactory.Flat("Dim", rect, new Color(0f, 0f, 0f, 0.88f)).rectTransform,
                Vector2.zero,
                Vector2.zero
            );
            var panel = UiFactory.Panel("Panel", rect, _panelColor).rectTransform;
            UiFactory.Stretch(panel, new Vector2(40f, 40f), new Vector2(-40f, -40f));
            var popup = rect.gameObject.AddComponent<PopPanel>();
            UiFactory.Wire(popup, "_group", group);
            UiFactory.Wire(popup, "_panel", panel);
            var screen = rect.gameObject.AddComponent<SkillTreeScreen>();
            WireScreen(screen, popup, panel);
            rect.gameObject.SetActive(false);
            return screen;
        }

        private static void WireScreen(SkillTreeScreen screen, PopPanel popup, Transform panel)
        {
            var skills = Page("SkillsPage", panel);
            UiFactory.Wire(screen, "_popup", popup);
            UiFactory.Wire(screen, "_skillsPage", skills.gameObject);
            UiFactory.Wire(screen, "_graph", GraphBuilder.Build(skills));
            UiFactory.Wire(screen, "_detail", DetailBuilder.Build(skills));
            UiFactory.Wire(screen, "_upgrades", UpgradePageBuilder.Build(Page("UpgradePage", panel)));
            ActivePickerBuilder.Add(screen, skills);
            UiFactory.Wire(screen, "_skillsTab", Header(panel, "SKILLS", new Vector2(0f, 1f), new Vector2(30f, -20f)));
            UiFactory.Wire(screen, "_weaponTab", Header(panel, "WEAPON", new Vector2(0f, 1f), new Vector2(270f, -20f)));
            UiFactory.Wire(screen, "_respec", Header(panel, "RESPEC", Vector2.one, new Vector2(-250f, -20f)));
            UiFactory.Wire(screen, "_close", Header(panel, "CLOSE", Vector2.one, new Vector2(-30f, -20f)));
            var wallet = UiFactory.Label("Wallet", panel, "EMBER 0   SCRAP 0", 38f);
            UiFactory.Place(wallet.rectTransform, new Vector2(0.5f, 1f), new Vector2(620f, 60f), new Vector2(0f, -25f));
            UiFactory.Wire(screen, "_wallet", wallet);
        }

        private static RectTransform Page(string name, Transform panel)
        {
            var page = UiFactory.Rect(name, panel);
            UiFactory.Stretch(page, new Vector2(20f, 20f), new Vector2(-20f, -110f));
            return page;
        }

        private static Button Header(Transform panel, string text, Vector2 anchor, Vector2 position)
        {
            var button = UiFactory.Button(text, panel, text, new Vector2(200f, 70f));
            UiFactory.Place(button.GetComponent<RectTransform>(), anchor, new Vector2(200f, 70f), position);
            return button;
        }
    }
}

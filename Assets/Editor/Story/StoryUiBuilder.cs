using ALS.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class StoryUiBuilder
    {
        public const string Folder = "Assets/UI/Prefabs/Story";
        private static readonly Color _scrapColor = new Color(1f, 0.78f, 0.25f);
        private static readonly Color _emberColor = new Color(1f, 0.42f, 0.16f);

        public static GameObject Build()
        {
            System.IO.Directory.CreateDirectory(Folder);
            var root = new GameObject("StoryUi", typeof(RectTransform), typeof(Canvas));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            var story = root.AddComponent<StoryUi>();
            UiFactory.Wire(story, "_hud", BuildHud(root.transform));
            UiFactory.Wire(story, "_screen", SkillScreenBuilder.Build(root.transform));
            return GraphBuilder.SaveTo(root, Folder, "StoryUi");
        }

        private static StoryHudView BuildHud(Transform parent)
        {
            var rect = UiFactory.Rect("Hud", parent);
            UiFactory.Stretch(rect, Vector2.zero, Vector2.zero);
            rect.gameObject.AddComponent<ALS.UI.SafeArea>();
            var hud = rect.gameObject.AddComponent<StoryHudView>();
            var counters = UiFactory.Panel("Counters", rect, new Color(0f, 0f, 0f, 0.55f)).rectTransform;
            var scrap = CounterLabel(counters, "Scrap", _scrapColor, -68f);
            var ember = CounterLabel(counters, "Ember", _emberColor, 68f);
            HudLayoutBuilder.ApplyCounters(counters);
            var interact = UiFactory.Button("Interact", rect, "WORKBENCH", new Vector2(380f, 96f));
            UiFactory.Place(
                interact.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0f),
                new Vector2(380f, 96f),
                new Vector2(0f, 170f)
            );
            interact.gameObject.SetActive(false);
            UiFactory.Wire(hud, "_scrap", scrap);
            UiFactory.Wire(hud, "_ember", ember);
            UiFactory.Wire(hud, "_interact", interact);
            ActiveButtonBuilder.Add(hud);
            MedkitButtonBuilder.Add(hud);
            HudLayoutBuilder.EnsureMeleeButton(hud);
            return hud;
        }

        private static TMP_Text CounterLabel(Transform parent, string caption, Color color, float offset)
        {
            var label = UiFactory.Label(caption, parent, "0", 30f);
            UiFactory.Place(
                label.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(128f, 48f),
                new Vector2(offset, 0f)
            );
            label.color = color;
            label.alignment = TextAlignmentOptions.Midline;
            return label;
        }
    }
}

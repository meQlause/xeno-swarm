using ALS.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class GraphBuilder
    {
        private static readonly Vector2 _nodeSize = new Vector2(160f, 84f);

        public static SkillGraphView Build(Transform page)
        {
            var scrollRect = UiFactory.Rect("Graph", page);
            UiFactory.Stretch(scrollRect, new Vector2(0f, 260f), Vector2.zero);
            UiFactory.Flat("Background", scrollRect, new Color(0f, 0f, 0f, 0.35f));
            var viewport = UiFactory.Flat("Viewport", scrollRect, new Color(1f, 1f, 1f, 0.01f));
            UiFactory.Stretch(viewport.rectTransform, Vector2.zero, Vector2.zero);
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var content = UiFactory.Rect("Content", viewport.transform);
            content.anchorMin = Vector2.zero;
            content.anchorMax = Vector2.zero;
            content.pivot = Vector2.zero;
            var scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport.rectTransform;
            scroll.content = content;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;
            return Wire(scrollRect.gameObject.AddComponent<SkillGraphView>(), scroll, content);
        }

        public static GameObject SaveTo(GameObject root, string folder, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, folder + "/" + name + ".prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static SkillGraphView Wire(SkillGraphView view, ScrollRect scroll, RectTransform content)
        {
            UiFactory.Wire(view, "_scroll", scroll);
            UiFactory.Wire(view, "_content", content);
            UiFactory.Wire(view, "_nodePrefab", BuildNodePrefab());
            UiFactory.Wire(view, "_linkPrefab", BuildLinkPrefab());
            return view;
        }

        private static SkillNodeButton BuildNodePrefab()
        {
            var root = UiFactory.Rect("SkillNode", null);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.zero;
            root.sizeDelta = _nodeSize;
            var selection = UiFactory.Panel("Selection", root, Color.white);
            UiFactory.Stretch(selection.rectTransform, new Vector2(-8f, -8f), new Vector2(8f, 8f));
            var frame = UiFactory.Panel("Frame", root, Color.white);
            UiFactory.Stretch(frame.rectTransform, Vector2.zero, Vector2.zero);
            var button = frame.gameObject.AddComponent<Button>();
            var title = UiFactory.Label("Title", root, "Node", 24f);
            UiFactory.Stretch(title.rectTransform, new Vector2(6f, 30f), new Vector2(-6f, -4f));
            var cost = UiFactory.Label("Cost", root, "0", 22f);
            UiFactory.Stretch(cost.rectTransform, new Vector2(6f, 4f), new Vector2(-6f, -54f));
            var node = root.gameObject.AddComponent<SkillNodeButton>();
            UiFactory.Wire(node, "_button", button);
            UiFactory.Wire(node, "_frame", frame);
            UiFactory.Wire(node, "_selection", selection);
            UiFactory.Wire(node, "_title", title);
            UiFactory.Wire(node, "_cost", cost);
            return SaveTo(root.gameObject, StoryUiBuilder.Folder, "SkillNode").GetComponent<SkillNodeButton>();
        }

        private static Image BuildLinkPrefab()
        {
            var link = UiFactory.Flat("SkillLink", null, new Color(0.45f, 0.62f, 0.66f, 0.9f));
            link.rectTransform.anchorMin = Vector2.zero;
            link.rectTransform.anchorMax = Vector2.zero;
            return SaveTo(link.gameObject, StoryUiBuilder.Folder, "SkillLink").GetComponent<Image>();
        }
    }
}

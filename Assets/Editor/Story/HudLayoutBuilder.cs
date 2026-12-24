using ALS.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class HudLayoutBuilder
    {
        private const string HudPrefabPath = "Assets/UI/Prefabs/HUD.prefab";
        private const string JoysticksPrefabPath = "Assets/UI/Prefabs/Joysticks.prefab";
        private const string StoryUiPrefabPath = StoryUiBuilder.Folder + "/StoryUi.prefab";
        private static readonly Color _meleeColor = new Color(1f, 0.4f, 0.26f, 1f);
        private static readonly Vector2 _pausePos = new Vector2(-100f, -65f);
        private static readonly Vector2 _countersPos = new Vector2(-160f, -37f);
        private static readonly Vector2 _moveStickPos = new Vector2(-740f, -328f);
        private static readonly Vector2 _aimStickPos = new Vector2(745f, -328f);
        private static readonly Vector2 _dodgePos = new Vector2(-130f, 415f);
        private static readonly Vector2 _dodgeSize = new Vector2(104f, 104f);
        private static readonly Vector2 _meleePos = new Vector2(-260f, 425f);
        private static readonly Vector2 _meleeSize = new Vector2(104f, 104f);
        private static readonly Vector2 _jumpPos = new Vector2(-395f, 385f);
        private static readonly Vector2 _jumpSize = new Vector2(100f, 100f);
        private static readonly Vector2 _activePos = new Vector2(-505f, 270f);
        private static readonly Vector2 _activeSize = new Vector2(96f, 96f);
        private static readonly Vector2 _medkitPos = new Vector2(-510f, 165f);
        private static readonly Vector2 _medkitSize = new Vector2(92f, 92f);

        [MenuItem("ALS/UI/Apply Clean HUD Layout")]
        public static void ApplyAll()
        {
            ApplyJoysticks();
            ApplyMainHud();
            ApplyStoryUi();
            AssetDatabase.SaveAssets();
        }

        public static ActionButton ConfigureCircleButton(Button button, Rect area, ButtonGlyph glyph, Color accent)
        {
            button.GetComponent<Image>().color = Color.clear;
            PlaceCorner((RectTransform)button.transform, new Vector2(1f, 0f), area.position, area.size);
            for (var index = button.transform.childCount - 1; index >= 0; index--)
            {
                Object.DestroyImmediate(button.transform.GetChild(index).gameObject);
            }

            var action = button.GetComponent<ActionButton>();
            if (action == null)
            {
                action = button.gameObject.AddComponent<ActionButton>();
            }

            var target = new SerializedObject(action);
            target.FindProperty("_look._glyph").enumValueIndex = (int)glyph;
            target.FindProperty("_look._accent").colorValue = accent;
            target.ApplyModifiedPropertiesWithoutUndo();
            return action;
        }

        public static void EnsureMeleeButton(StoryHudView hud)
        {
            var existing = hud.transform.Find("MeleeButton");
            var button =
                existing != null
                    ? existing.GetComponent<Button>()
                    : UiFactory.Button("MeleeButton", hud.transform, string.Empty, _meleeSize);
            var area = new Rect(_meleePos, _meleeSize);
            var action = ConfigureCircleButton(button, area, ButtonGlyph.Melee, _meleeColor);
            UiFactory.Wire(hud, "_melee", button);
            UiFactory.Wire(hud, "_meleeRing", action);
        }

        public static void ApplyCounters(RectTransform counters)
        {
            UiFactory.Place(counters, Vector2.one, new Vector2(280f, 56f), _countersPos);
            UpdateCounter(counters.Find("Scrap"), -68f);
            UpdateCounter(counters.Find("Ember"), 68f);
        }

        private static void ApplyJoysticks()
        {
            var root = PrefabUtility.LoadPrefabContents(JoysticksPrefabPath);
            var center = new Vector2(0.5f, 0.5f);
            PlaceCorner((RectTransform)root.transform.Find("MoveBase"), center, _moveStickPos);
            PlaceCorner((RectTransform)root.transform.Find("MoveKnob"), center, _moveStickPos);
            PlaceCorner((RectTransform)root.transform.Find("AimBase"), center, _aimStickPos);
            PlaceCorner((RectTransform)root.transform.Find("AimKnob"), center, _aimStickPos);
            SavePrefab(root, JoysticksPrefabPath);
        }

        private static void ApplyMainHud()
        {
            var root = PrefabUtility.LoadPrefabContents(HudPrefabPath);
            PlaceCorner((RectTransform)root.transform.Find("SafeArea/PauseButton"), Vector2.one, _pausePos);
            var corner = new Vector2(1f, 0f);
            PlaceCorner((RectTransform)root.transform.Find("SafeArea/DodgeButton"), corner, _dodgePos, _dodgeSize);
            PlaceCorner((RectTransform)root.transform.Find("SafeArea/JumpButton"), corner, _jumpPos, _jumpSize);
            SavePrefab(root, HudPrefabPath);
        }

        private static void ApplyStoryUi()
        {
            var root = PrefabUtility.LoadPrefabContents(StoryUiPrefabPath);
            var hud = root.GetComponentInChildren<StoryHudView>(true);
            if (hud.GetComponent<ALS.UI.SafeArea>() == null)
            {
                hud.gameObject.AddComponent<ALS.UI.SafeArea>();
            }

            ApplyCounters((RectTransform)hud.transform.Find("Counters"));
            ApplyStoryButtons(hud);
            SavePrefab(root, StoryUiPrefabPath);
        }

        private static void ApplyStoryButtons(StoryHudView hud)
        {
            var hudObject = new SerializedObject(hud);
            var active = (Button)hudObject.FindProperty("_active").objectReferenceValue;
            if (active == null)
            {
                ActiveButtonBuilder.Add(hud);
                active = (Button)new SerializedObject(hud).FindProperty("_active").objectReferenceValue;
            }

            PlaceCorner((RectTransform)active.transform, new Vector2(1f, 0f), _activePos, _activeSize);
            var medkit = (Button)hudObject.FindProperty("_medkit").objectReferenceValue;
            if (medkit == null)
            {
                MedkitButtonBuilder.Add(hud);
                medkit = (Button)new SerializedObject(hud).FindProperty("_medkit").objectReferenceValue;
            }

            PlaceCorner((RectTransform)medkit.transform, new Vector2(1f, 0f), _medkitPos, _medkitSize);
            EnsureMeleeButton(hud);
        }

        private static void UpdateCounter(Transform target, float offset)
        {
            if (target == null)
            {
                return;
            }

            var label = target.GetComponent<TMP_Text>();
            label.fontSize = 30f;
            var center = new Vector2(0.5f, 0.5f);
            UiFactory.Place(label.rectTransform, center, new Vector2(128f, 48f), new Vector2(offset, 0f));
        }

        private static void PlaceCorner(RectTransform rect, Vector2 anchor, Vector2 position)
        {
            PlaceCorner(rect, anchor, position, rect.sizeDelta);
        }

        private static void PlaceCorner(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static void SavePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}

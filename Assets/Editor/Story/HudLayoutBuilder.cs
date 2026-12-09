using ALS.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class HudLayoutBuilder
    {
        public const string CircleFramePath = "Assets/UI/Sprites/Frames/UI_WeaponSlot_Normal.png";
        public const string CooldownRingPath = "Assets/UI/Sprites/Frames/UI_WeaponSlot_CooldownRing.png";
        private const string HudPrefabPath = "Assets/UI/Prefabs/HUD.prefab";
        private const string JoysticksPrefabPath = "Assets/UI/Prefabs/Joysticks.prefab";
        private const string StoryUiPrefabPath = StoryUiBuilder.Folder + "/StoryUi.prefab";
        private static readonly Color _ringColor = new Color(1f, 0.478f, 0.102f, 1f);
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

        public static ActionButton ConfigureCircleButton(Button button, Vector2 size, Vector2 position)
        {
            var image = button.GetComponent<Image>();
            image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CircleFramePath);
            image.type = Image.Type.Simple;
            image.color = Color.white;
            PlaceCorner((RectTransform)button.transform, new Vector2(1f, 0f), position, size);
            var ring = EnsureRing(button.transform);
            var action = button.GetComponent<ActionButton>();
            if (action == null)
            {
                action = button.gameObject.AddComponent<ActionButton>();
            }

            UiFactory.Wire(action, "_ring", ring);
            return action;
        }

        public static void EnsureMeleeButton(StoryHudView hud)
        {
            var existing = hud.transform.Find("MeleeButton");
            var button =
                existing != null
                    ? existing.GetComponent<Button>()
                    : UiFactory.Button("MeleeButton", hud.transform, "MELEE", _meleeSize);
            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.text = "MELEE";
            label.fontSize = 20f;
            label.fontStyle = FontStyles.Bold;
            label.color = UiPalette.Normal;
            var action = ConfigureCircleButton(button, _meleeSize, _meleePos);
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
            ResizeActionButton(root.transform.Find("SafeArea/DodgeButton"), _dodgePos, _dodgeSize, 56f);
            ResizeActionButton(root.transform.Find("SafeArea/JumpButton"), _jumpPos, _jumpSize, 54f);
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

            ConfigureCircleButton(active, _activeSize, _activePos);
            var medkit = (Button)hudObject.FindProperty("_medkit").objectReferenceValue;
            if (medkit == null)
            {
                MedkitButtonBuilder.Add(hud);
                medkit = (Button)new SerializedObject(hud).FindProperty("_medkit").objectReferenceValue;
            }

            ConfigureCircleButton(medkit, _medkitSize, _medkitPos);
            MedkitButtonBuilder.ApplyStyle(medkit);
            EnsureMeleeButton(hud);
        }

        private static void ResizeActionButton(Transform target, Vector2 position, Vector2 size, float iconSize)
        {
            var rect = (RectTransform)target;
            PlaceCorner(rect, new Vector2(1f, 0f), position, size);
            var ring = (RectTransform)target.Find("Ring");
            ring.sizeDelta = size;
            var icon = (RectTransform)target.Find("Icon");
            icon.sizeDelta = new Vector2(iconSize, iconSize);
        }

        private static Image EnsureRing(Transform parent)
        {
            var existing = parent.Find("Ring");
            var ring = existing != null ? existing.GetComponent<Image>() : UiFactory.Flat("Ring", parent, _ringColor);
            ring.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CooldownRingPath);
            ring.color = _ringColor;
            ring.type = Image.Type.Filled;
            ring.fillMethod = Image.FillMethod.Radial360;
            ring.fillOrigin = (int)Image.Origin360.Top;
            ring.fillClockwise = true;
            ring.raycastTarget = false;
            UiFactory.Stretch(ring.rectTransform, Vector2.zero, Vector2.zero);
            return ring;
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

using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ExtrasHudView : MonoBehaviour
    {
        private const float BuffLeft = 24f;
        private const float BuffStartY = -132f;
        private const float BuffStepY = 32f;
        private const float BuffWidth = 280f;
        private const float BuffHeight = 30f;
        private const float BuffFontSize = 24f;
        private const float GrenadeSize = 92f;
        private const float GrenadePosX = -116f;
        private const float GrenadePosY = 530f;
        private const float GrenadeLabelSize = 18f;
        private const float GrenadeCountSize = 28f;

        private static readonly Color _circleColor = new Color(0.05f, 0.08f, 0.11f, 0.92f);
        private static readonly Color _ringColor = new Color(1f, 0.48f, 0.10f, 1f);

        private static readonly Color[] _buffColors =
        {
            new Color(1f, 0.55f, 0.15f, 1f),
            new Color(0.3f, 0.7f, 1f, 1f),
            new Color(0.4f, 1f, 0.9f, 1f),
        };

        private static readonly string[] _buffNames = { "OVERDRIVE", "SHIELD", "PIERCING" };

        private readonly TMP_Text[] _buffTexts = new TMP_Text[_buffNames.Length];
        private readonly int[] _shownSeconds = new int[_buffNames.Length];
        private RadarSprites _sprites;
        private Button _grenade;
        private TMP_Text _grenadeCount;

        public event Action GrenadePressed;

        public static ExtrasHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("ExtrasHud", parent);
            var view = root.gameObject.AddComponent<ExtrasHudView>();
            view.Build();
            return view;
        }

        public void SetGrenades(int count)
        {
            _grenadeCount.text = count.ToString();
            _grenade.gameObject.SetActive(count > 0);
        }

        public void SetBuff(BuffKind kind, float remaining)
        {
            var seconds = Mathf.CeilToInt(remaining);
            if (_shownSeconds[(int)kind] == seconds)
            {
                return;
            }

            _shownSeconds[(int)kind] = seconds;
            var text = _buffTexts[(int)kind];
            text.gameObject.SetActive(seconds > 0);
            text.text = _buffNames[(int)kind] + " " + seconds;
        }

        private void Build()
        {
            _sprites = RadarSprites.Create();
            RuntimeUi.Stretch((RectTransform)transform);
            for (var index = 0; index < _buffTexts.Length; index++)
            {
                var pos = new Vector2(BuffLeft, BuffStartY - (index * BuffStepY));
                var text = MakeText("Buff" + index, new Vector2(0f, 1f), pos, new Vector2(BuffWidth, BuffHeight));
                text.fontSize = BuffFontSize;
                text.fontStyle = FontStyles.Bold;
                text.alignment = TextAlignmentOptions.MidlineLeft;
                text.color = _buffColors[index];
                text.gameObject.SetActive(false);
                _buffTexts[index] = text;
            }

            BuildGrenadeButton();
        }

        private void BuildGrenadeButton()
        {
            var button = RuntimeUi.Button("GrenadeButton", transform, _circleColor, "GREN");
            var rect = (RectTransform)button.transform;
            RuntimeUi.Place(rect, new Vector2(1f, 0f), new Vector2(GrenadeSize, GrenadeSize), Vector2.zero);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(GrenadePosX, GrenadePosY);
            button.GetComponent<Image>().sprite = _sprites.Circle;
            var title = button.GetComponentInChildren<TMP_Text>();
            title.fontSize = GrenadeLabelSize;
            title.color = UiPalette.Normal;
            var ring = RuntimeUi.Panel("Ring", button.transform, _ringColor);
            ring.sprite = _sprites.OuterRing;
            RuntimeUi.Stretch(ring.rectTransform);
            _grenade = button;
            _grenade.onClick.AddListener(() => GrenadePressed?.Invoke());
            BuildGrenadeCount(button.transform);
            button.gameObject.SetActive(false);
        }

        private void BuildGrenadeCount(Transform parent)
        {
            _grenadeCount = MakeText("Count", new Vector2(1f, 0f), new Vector2(6f, -6f), new Vector2(44f, 36f));
            _grenadeCount.transform.SetParent(parent, false);
            _grenadeCount.alignment = TextAlignmentOptions.MidlineRight;
            _grenadeCount.fontStyle = FontStyles.Bold;
            _grenadeCount.fontSize = GrenadeCountSize;
            _grenadeCount.color = UiPalette.Crit;
        }

        private TMP_Text MakeText(string label, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var text = RuntimeUi.Label(label, transform, string.Empty, BuffFontSize);
            RuntimeUi.Place(text.rectTransform, anchor, size, position);
            return text;
        }

        private void OnDestroy()
        {
            _sprites?.Dispose();
        }
    }
}

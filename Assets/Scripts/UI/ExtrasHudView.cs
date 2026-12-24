using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ExtrasHudView : MonoBehaviour
    {
        private const float BuffLeft = 116f;
        private const float BuffStartY = -138f;
        private const float BuffStepY = 46f;
        private const float BuffWidth = 250f;
        private const float BuffHeight = 40f;
        private const float BuffFontSize = 26f;
        private const float GrenadeSize = 92f;
        private const float GrenadePosX = -116f;
        private const float GrenadePosY = 530f;
        private const string EmptyText = "EMPTY";

        private static readonly Color _grenadeColor = new Color(1f, 0.48f, 0.1f, 1f);

        private static readonly Color[] _buffColors =
        {
            new Color(1f, 0.55f, 0.15f, 1f),
            new Color(0.3f, 0.7f, 1f, 1f),
            new Color(0.4f, 1f, 0.9f, 1f),
        };

        private static readonly string[] _buffFormats = { "OVERDRIVE {0}s", "SHIELD {0}s", "PIERCING {0}s" };

        private readonly TMP_Text[] _buffTexts = new TMP_Text[_buffFormats.Length];
        private readonly int[] _shownSeconds = new int[_buffFormats.Length];
        private Button _grenade;
        private ActionButton _grenadeFace;
        private bool _hasCarried;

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
            _hasCarried |= count > 0;
            _grenade.gameObject.SetActive(_hasCarried);
            _grenadeFace.SetStock(count, count > 0 ? string.Empty : EmptyText);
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
            text.transform.parent.gameObject.SetActive(seconds > 0);
            text.SetText(_buffFormats[(int)kind], seconds);
        }

        private void Build()
        {
            RuntimeUi.Stretch((RectTransform)transform);
            var skin = HudSkin.Load();
            for (var index = 0; index < _buffTexts.Length; index++)
            {
                var text = SkinParts.Chip("Buff" + index, transform, skin, BuffFontSize);
                text.color = _buffColors[index];
                var plate = (RectTransform)text.transform.parent;
                var place = new Vector2(BuffLeft, BuffStartY - (index * BuffStepY));
                RuntimeUi.Place(plate, new Vector2(0f, 1f), new Vector2(BuffWidth, BuffHeight), place);
                plate.gameObject.SetActive(false);
                _buffTexts[index] = text;
            }

            BuildGrenadeButton();
        }

        private void BuildGrenadeButton()
        {
            var image = RuntimeUi.Panel("GrenadeButton", transform, Color.clear);
            image.raycastTarget = true;
            var rect = image.rectTransform;
            RuntimeUi.Place(rect, new Vector2(1f, 0f), new Vector2(GrenadeSize, GrenadeSize), Vector2.zero);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(GrenadePosX, GrenadePosY);
            _grenade = image.gameObject.AddComponent<Button>();
            _grenade.onClick.AddListener(() => GrenadePressed?.Invoke());
            var look = new ButtonLook(ButtonGlyph.Grenade, _grenadeColor);
            _grenadeFace = ActionButton.Create(rect, look);
            image.gameObject.SetActive(false);
        }
    }
}

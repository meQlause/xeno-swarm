using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ExtrasHudView : MonoBehaviour
    {
        private static readonly Color[] _buffColors =
        {
            new Color(1f, 0.55f, 0.15f, 1f),
            new Color(0.3f, 0.7f, 1f, 1f),
            new Color(0.4f, 1f, 0.9f, 1f),
        };

        private static readonly string[] _buffNames = { "OVERDRIVE", "SHIELD", "PIERCING" };

        private readonly TMP_Text[] _buffTexts = new TMP_Text[_buffNames.Length];
        private readonly int[] _shownSeconds = new int[_buffNames.Length];
        private Button _grenade;
        private TMP_Text _grenadeCount;

        public event Action GrenadePressed;

        public static ExtrasHudView Create(Transform parent)
        {
            var root = new GameObject("ExtrasHud", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var view = root.AddComponent<ExtrasHudView>();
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
            var rect = (RectTransform)transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            for (var index = 0; index < _buffTexts.Length; index++)
            {
                _buffTexts[index] = MakeText(
                    "Buff" + index,
                    new Vector2(0f, 1f),
                    new Vector2(160f, -150f - (index * 36f))
                );
                _buffTexts[index].color = _buffColors[index];
                _buffTexts[index].gameObject.SetActive(false);
            }

            BuildGrenadeButton();
        }

        private void BuildGrenadeButton()
        {
            var button = new GameObject("GrenadeButton", typeof(RectTransform), typeof(Image), typeof(Button));
            button.transform.SetParent(transform, false);
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(1f, 0.5f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.sizeDelta = new Vector2(110f, 110f);
            rect.anchoredPosition = new Vector2(-90f, 120f);
            button.GetComponent<Image>().color = new Color(1f, 0.45f, 0.1f, 0.75f);
            _grenade = button.GetComponent<Button>();
            _grenade.onClick.AddListener(() => GrenadePressed?.Invoke());
            _grenadeCount = MakeText("Count", new Vector2(0.5f, 0.5f), Vector2.zero);
            _grenadeCount.transform.SetParent(button.transform, false);
            _grenadeCount.alignment = TextAlignmentOptions.Center;
            _grenadeCount.fontSize = 48f;
            button.SetActive(false);
        }

        private TMP_Text MakeText(string label, Vector2 anchor, Vector2 position)
        {
            var holder = new GameObject(label, typeof(RectTransform));
            holder.transform.SetParent(transform, false);
            var rect = (RectTransform)holder.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(300f, 40f);
            var text = holder.AddComponent<TextMeshProUGUI>();
            text.fontSize = 28f;
            text.raycastTarget = false;
            return text;
        }
    }
}

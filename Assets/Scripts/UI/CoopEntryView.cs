using System;
using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class CoopEntryView : MonoBehaviour
    {
        private const float CardWidth = 680f;
        private const float CardHeight = 640f;
        private const float RowWidth = 560f;
        private const float FieldHeight = 68f;
        private const float ButtonHeight = 76f;
        private const int AddressLimit = 15;
        private const int PortLimit = 5;

        private static readonly Color _backdropColor = new Color(0.03f, 0.05f, 0.08f, 1f);
        private static readonly Color _cardColor = new Color(0.06f, 0.09f, 0.13f, 0.96f);
        private static readonly Color _mutedColor = new Color(0.68f, 0.8f, 0.85f, 1f);
        private static readonly Color _errorColor = new Color(1f, 0.45f, 0.35f, 1f);
        private static readonly Color _connectColor = new Color(0.11f, 0.34f, 0.2f, 1f);
        private static readonly Color _backColor = new Color(0.16f, 0.19f, 0.23f, 1f);

        private TMP_InputField _address;
        private TMP_InputField _port;
        private TMP_Text _status;

        public event Action<string, string> ConnectPressed;
        public event Action BackPressed;

        public static CoopEntryView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("CoopEntry", parent);
            RuntimeUi.Stretch(root);
            var view = root.gameObject.AddComponent<CoopEntryView>();
            view.Build();
            root.gameObject.SetActive(false);
            return view;
        }

        public void Show(string address, string port)
        {
            _address.text = address;
            _port.text = port;
            SetStatus(string.Empty, false);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        public void SetStatus(string text, bool isError)
        {
            _status.text = text;
            _status.color = isError ? _errorColor : _mutedColor;
        }

        private static void AddLabel(Transform parent, string text, float posY)
        {
            var label = RuntimeUi.Label("Label", parent, text, 22f);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.color = _mutedColor;
            Place(label.rectTransform, 34f, posY);
        }

        private static void Place(RectTransform rect, float height, float posY)
        {
            RuntimeUi.Place(rect, new Vector2(0.5f, 1f), new Vector2(RowWidth, height), new Vector2(0f, posY));
        }

        private void Build()
        {
            var backdrop = RuntimeUi.Panel("Backdrop", transform, _backdropColor);
            backdrop.raycastTarget = true;
            RuntimeUi.Stretch(backdrop.rectTransform);
            var card = RuntimeUi.Panel("Card", transform, _cardColor);
            var center = new Vector2(0.5f, 0.5f);
            RuntimeUi.Place(card.rectTransform, center, new Vector2(CardWidth, CardHeight), Vector2.zero);
            var title = RuntimeUi.Label("Title", card.transform, "CO-OP", 44f);
            title.alignment = TextAlignmentOptions.Center;
            title.fontStyle = FontStyles.Bold;
            title.color = UiPalette.Normal;
            Place(title.rectTransform, 60f, -30f);
            BuildFields(card.transform);
            BuildButtons(card.transform);
        }

        private void BuildFields(Transform parent)
        {
            AddLabel(parent, "SERVER IP", -120f);
            _address = RuntimeInput.Create(
                parent,
                "203.0.113.5",
                AddressLimit,
                TouchScreenKeyboardType.NumbersAndPunctuation
            );
            Place((RectTransform)_address.transform, FieldHeight, -156f);
            AddLabel(parent, "PORT (OPTIONAL)", -240f);
            _port = RuntimeInput.Create(parent, "7777", PortLimit, TouchScreenKeyboardType.NumberPad);
            Place((RectTransform)_port.transform, FieldHeight, -276f);
            _status = RuntimeUi.Label("Status", parent, string.Empty, 24f);
            _status.alignment = TextAlignmentOptions.Center;
            Place(_status.rectTransform, 40f, -362f);
        }

        private void BuildButtons(Transform parent)
        {
            var connect = RuntimeUi.Button("Connect", parent, _connectColor, "CONNECT");
            Place(connect.GetComponent<RectTransform>(), ButtonHeight, -430f);
            connect.onClick.AddListener(() => ConnectPressed?.Invoke(_address.text, _port.text));
            var back = RuntimeUi.Button("Back", parent, _backColor, "BACK");
            Place(back.GetComponent<RectTransform>(), ButtonHeight, -524f);
            back.onClick.AddListener(() => BackPressed?.Invoke());
        }
    }
}

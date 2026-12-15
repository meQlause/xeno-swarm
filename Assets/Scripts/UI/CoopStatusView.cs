using System;
using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class CoopStatusView : MonoBehaviour
    {
        private const float StatusFontSize = 40f;
        private const float StatusWidth = 1000f;
        private const float StatusHeight = 80f;
        private const float BackWidth = 300f;
        private const float BackHeight = 80f;
        private const float BackOffset = -110f;

        private static readonly Color _backdropColor = new Color(0.03f, 0.05f, 0.08f, 1f);
        private static readonly Color _backColor = new Color(0.16f, 0.19f, 0.23f, 1f);

        private TMP_Text _status;

        public event Action BackPressed;

        public static CoopStatusView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("CoopStatus", parent);
            RuntimeUi.Stretch(root);
            var view = root.gameObject.AddComponent<CoopStatusView>();
            view.Build();
            return view;
        }

        public void SetStatus(string text) => _status.text = text;

        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);

        private void Build()
        {
            var backdrop = RuntimeUi.Panel("Backdrop", transform, _backdropColor);
            backdrop.raycastTarget = true;
            RuntimeUi.Stretch(backdrop.rectTransform);
            _status = RuntimeUi.Label("Status", transform, string.Empty, StatusFontSize);
            _status.alignment = TextAlignmentOptions.Center;
            _status.fontStyle = FontStyles.Bold;
            _status.color = UiPalette.Normal;
            var center = new Vector2(0.5f, 0.5f);
            RuntimeUi.Place(_status.rectTransform, center, new Vector2(StatusWidth, StatusHeight), Vector2.zero);
            var back = RuntimeUi.Button("Back", transform, _backColor, "BACK");
            var size = new Vector2(BackWidth, BackHeight);
            RuntimeUi.Place(back.GetComponent<RectTransform>(), center, size, new Vector2(0f, BackOffset));
            back.onClick.AddListener(() => BackPressed?.Invoke());
        }
    }
}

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
        private const float BackHeight = 96f;
        private const float BackOffset = -120f;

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
            var skin = HudSkin.Load();
            PlanetBackdrop.Create(transform);
            _status = SkinParts.Text("Status", transform, skin, StatusFontSize);
            _status.alignment = TextAlignmentOptions.Center;
            var center = new Vector2(0.5f, 0.5f);
            RuntimeUi.Place(_status.rectTransform, center, new Vector2(StatusWidth, StatusHeight), Vector2.zero);
            var size = new Vector2(BackWidth, BackHeight);
            var back = SkinButton.Create("BACK", transform, skin, size);
            RuntimeUi.Place(back.GetComponent<RectTransform>(), center, size, new Vector2(0f, BackOffset));
            back.onClick.AddListener(() => BackPressed?.Invoke());
        }
    }
}

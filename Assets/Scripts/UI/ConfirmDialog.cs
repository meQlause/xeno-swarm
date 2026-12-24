using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ConfirmDialog : MonoBehaviour
    {
        private const float TitleSize = 50f;
        private const float DetailSize = 34f;
        private const float MinimumTitleSize = 30f;
        private const float Padding = 56f;
        private const float OpenSeconds = 0.22f;
        private const float ClosedScale = 0.88f;
        private const string RefuseText = "NO, GO BACK";

        private static readonly Vector2 _panelSize = new Vector2(820f, 470f);
        private static readonly Vector2 _buttonSize = new Vector2(340f, 104f);
        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Color _shadeColor = new Color(0f, 0.01f, 0.02f, 0.72f);

        private RectTransform _panel;
        private TMP_Text _title;
        private TMP_Text _detail;
        private TMP_Text _accept;
        private Action _accepted;

        public bool IsOpen => gameObject.activeSelf;

        public static ConfirmDialog Create(Transform parent)
        {
            var shade = RuntimeUi.Panel("Confirm", parent, _shadeColor);
            shade.raycastTarget = true;
            RuntimeUi.Stretch(shade.rectTransform);
            var dialog = shade.gameObject.AddComponent<ConfirmDialog>();
            dialog.Build(HudSkin.Load());
            shade.gameObject.SetActive(false);
            return dialog;
        }

        public void Ask(ConfirmText text, Action accepted)
        {
            _accepted = accepted;
            _title.text = text.Title;
            _detail.text = text.Detail;
            _accept.text = text.Accept;
            gameObject.SetActive(true);
            _panel.DOKill();
            _panel.localScale = Vector3.one * ClosedScale;
            _panel.DOScale(1f, OpenSeconds).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void Close() => gameObject.SetActive(false);

        private void Accept()
        {
            Close();
            _accepted();
        }

        private void Build(HudSkin skin)
        {
            var face = RuntimeUi.Panel("Panel", transform, Color.white);
            face.sprite = skin.Panel;
            face.type = Image.Type.Sliced;
            _panel = face.rectTransform;
            RuntimeUi.Place(_panel, _middle, _panelSize, Vector2.zero);
            _title = Line(skin, "Title", TitleSize, new Rect(0f, 142f, 0f, 76f));
            _title.color = UiPalette.Cooling;
            TextFit.OneLine(_title, MinimumTitleSize);
            _detail = Line(skin, "Detail", DetailSize, new Rect(0f, 26f, 0f, 132f));
            var refuse = AddButton(skin, RefuseText, -1f);
            refuse.onClick.AddListener(Close);
            var accept = AddButton(skin, "Accept", 1f);
            accept.onClick.AddListener(Accept);
            _accept = accept.GetComponentInChildren<TMP_Text>();
            _accept.color = UiPalette.Crit;
        }

        private TMP_Text Line(HudSkin skin, string label, float size, Rect area)
        {
            var text = SkinParts.Text(label, _panel, skin, size);
            text.alignment = TextAlignmentOptions.Center;
            var box = new Vector2(_panelSize.x - (Padding * 2f), area.height);
            RuntimeUi.Place(text.rectTransform, _middle, box, area.position);
            return text;
        }

        private Button AddButton(HudSkin skin, string heading, float side)
        {
            var button = SkinButton.Create(heading, _panel, skin, _buttonSize);
            var place = new Vector2(side * ((_buttonSize.x * 0.5f) + 14f), -140f);
            RuntimeUi.Place((RectTransform)button.transform, _middle, _buttonSize, place);
            return button;
        }

        private void OnDestroy() => _panel.DOKill();
    }
}

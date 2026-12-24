using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class WeaponSwapView : MonoBehaviour
    {
        private const float ButtonSize = 90f;
        private const float ButtonCut = 26.4f;
        private const float GlassMargin = 25f;
        private const float GlassBody = 0.34f;
        private const float PressPulse = 0.9f;
        private const float PressTilt = 10f;
        private const float PressDrop = 4f;
        private const float PressShrink = 0.07f;
        private const float PictureWidth = 72f;
        private const float ShadowBlur = 3f;
        private const float PictureDepth = 22f;
        private const float EmptyPictureAlpha = 0.5f;
        private const float HopArc = 28f;
        private const string CaptionText = "SWAP";
        private const string EmptyText = "EMPTY";
        private const string RoundsFormat = "{0}";

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 _bottomRight = new Vector2(1f, 0f);
        private static readonly Vector2 _size = new Vector2(ButtonSize, ButtonSize);
        private static readonly Vector2 _position = new Vector2(-560f, 125f);
        private static readonly Vector2 _shadowShift = new Vector2(2.5f, -4f);
        private static readonly Vector3 _tilt = new Vector3(5f, -7f, 0f);
        private static readonly Color _emptyColor = new Color32(107, 133, 143, 255);

        private Button _button;
        private RectTransform _face;
        private HudShape _glass;
        private WeaponPicture _picture;
        private TMP_Text _caption;
        private TMP_Text _rounds;
        private int _shownRounds = -1;

        public event Action Pressed;

        public Transform Slot => _face;

        public static WeaponSwapView Create(Transform parent, Texture picture)
        {
            var root = RuntimeUi.Rect("WeaponSwap", parent);
            RuntimeUi.Place(root, _bottomRight, _size, _position);
            var view = root.gameObject.AddComponent<WeaponSwapView>();
            view.Build(WeaponHudStyle.Load());
            view._picture.SetPicture(picture);
            view.Render(new WeaponSwapMotion(), root);
            return view;
        }

        public void SetVisible(bool isVisible) => gameObject.SetActive(isVisible);

        public void SetRounds(int rounds)
        {
            if (rounds == _shownRounds)
            {
                return;
            }

            _shownRounds = rounds;
            var isEmpty = rounds <= 0;
            _button.interactable = !isEmpty;
            _glass.color = isEmpty ? _emptyColor : UiPalette.Cooling;
            _caption.color = _glass.color;
            _rounds.color = isEmpty ? UiPalette.Overheat : UiPalette.Normal;
            _picture.SetAlpha(isEmpty ? EmptyPictureAlpha : 1f);
            if (isEmpty)
            {
                _rounds.SetText(EmptyText);
                return;
            }

            _rounds.SetText(RoundsFormat, rounds);
        }

        public void Render(WeaponSwapMotion motion, Transform slot)
        {
            var press = motion.Press;
            var scale = 1f - (PressShrink * press);
            _glass.SetLook(new Vector4(ButtonCut, 0f, PressPulse * press, GlassBody));
            _face.localScale = new Vector3(scale, scale, 1f);
            _face.localRotation = Quaternion.Euler(_tilt.x + (PressTilt * press), _tilt.y, _tilt.z);
            _face.anchoredPosition = new Vector2(0f, -PressDrop * press);
            PlacePicture(motion, slot);
        }

        private void PlacePicture(WeaponSwapMotion motion, Transform slot)
        {
            if (!motion.IsHopping)
            {
                _picture.Root.localPosition = Vector3.zero;
                _picture.Lift(PictureDepth, _shadowShift);
                return;
            }

            var arc = Mathf.Sin(Mathf.PI * motion.Hop) * HopArc * transform.lossyScale.x;
            _picture.Root.position = Vector3.Lerp(slot.position, _face.position, motion.Hop) + new Vector3(0f, arc, 0f);
        }

        private void Build(WeaponHudStyle style)
        {
            _face = RuntimeUi.Rect("Face", transform);
            RuntimeUi.Place(_face, _middle, _size, Vector2.zero);
            _glass = HudShape.Create("Glass", _face, style.Glass, GlassMargin);
            RuntimeUi.Stretch(_glass.rectTransform);
            _glass.raycastTarget = true;
            _button = gameObject.AddComponent<Button>();
            _button.transition = Selectable.Transition.None;
            _button.targetGraphic = _glass;
            _button.onClick.AddListener(() => Pressed?.Invoke());
            _picture = new WeaponPicture(_face, style, PictureWidth, ShadowBlur);
            _caption = style.AddBody("Caption", _face, 15f, new Rect(0f, 27f, 70f, 20f));
            _caption.text = CaptionText;
            _caption.alignment = TextAlignmentOptions.Center;
            TextFit.OneLine(_caption, 10f);
            _rounds = style.AddBody("Rounds", _face, 16f, new Rect(0f, -27f, 64f, 20f));
            _rounds.alignment = TextAlignmentOptions.Center;
            TextFit.OneLine(_rounds, 10f);
        }
    }
}

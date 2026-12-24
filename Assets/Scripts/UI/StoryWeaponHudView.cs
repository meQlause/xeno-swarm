using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryWeaponHudView : MonoBehaviour
    {
        private const int LowDenominator = 4;
        private const float GaugeCells = 12f;
        private const float GaugeMargin = 7f;
        private const float CardCut = 20.4f;
        private const float CardMargin = 25f;
        private const float CardBody = 0.34f;
        private const float PictureWidth = 92f;
        private const float ShadowBlur = 3f;
        private const float PictureDepth = 24f;
        private const float SweepSeconds = 0.4f;
        private const float ArrivalTurn = 4f;
        private const float ArrivalDrop = 2.5f;
        private const float WaitingAlpha = 0.3f;
        private const float WaitingAt = 0.3f;
        private const float WaitingSeconds = 0.2f;
        private const string AmmoFormat = "{0}<size=62%><color=#BFD9E3> / {1}";
        private const string EmptyText = "EMPTY";

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 _bottomRight = new Vector2(1f, 0f);
        private static readonly Vector2 _size = new Vector2(236f, 86f);
        private static readonly Vector2 _position = new Vector2(-560f, 24f);
        private static readonly Vector2 _shadowShift = new Vector2(2.5f, -5f);
        private static readonly Vector3 _tilt = new Vector3(5f, -7f, 0f);
        private static readonly Color _busyColor = new Color32(255, 196, 64, 255);

        private RectTransform _face;
        private HudShape _glass;
        private HudShape _gauge;
        private WeaponPicture _picture;
        private RectTransform _slot;
        private TMP_Text _title;
        private TMP_Text _ammo;
        private string _shownTitle;
        private int _magazine = -1;
        private int _reserve = -1;
        private int _magazineSize = -1;

        public event Action ReloadPressed;

        public Transform Slot => _slot;

        private bool IsLow => _magazine * LowDenominator <= _magazineSize;

        public static StoryWeaponHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("StoryWeaponHud", parent);
            RuntimeUi.Place(root, _bottomRight, _size, _position);
            var view = root.gameObject.AddComponent<StoryWeaponHudView>();
            view.Build(WeaponHudStyle.Load());
            view.Render(new WeaponSwapMotion());
            return view;
        }

        public void SetPicture(Texture picture) => _picture.SetPicture(picture);

        public void SetWeapon(string title)
        {
            if (title != _shownTitle)
            {
                _shownTitle = title;
                _title.text = title.ToUpperInvariant();
            }
        }

        public void SetAmmo(int magazine, int reserve, int magazineSize)
        {
            if (magazine == _magazine && reserve == _reserve && magazineSize == _magazineSize)
            {
                return;
            }

            _magazine = magazine;
            _reserve = reserve;
            _magazineSize = magazineSize;
            _ammo.color = IsLow ? UiPalette.Overheat : UiPalette.Normal;
            if (magazine + reserve <= 0)
            {
                _ammo.SetText(EmptyText);
                return;
            }

            _ammo.SetText(AmmoFormat, (float)magazine, (float)reserve);
        }

        public void ShowRounds()
        {
            _gauge.color = IsLow ? UiPalette.Overheat : UiPalette.Cooling;
            SetGauge(_magazineSize > 0 ? (float)_magazine / _magazineSize : 0f);
        }

        public void ShowBusy(float progress)
        {
            _gauge.color = _busyColor;
            SetGauge(progress);
        }

        public void Render(WeaponSwapMotion motion)
        {
            var arrival = motion.Arrival;
            var sweep = arrival > 0f ? Mathf.Clamp01(motion.SinceDocked / SweepSeconds) : 0f;
            _glass.SetLook(new Vector4(CardCut, sweep, arrival, CardBody));
            _face.localRotation = Quaternion.Euler(_tilt.x, _tilt.y + (ArrivalTurn * arrival), _tilt.z);
            _face.anchoredPosition = new Vector2(0f, -ArrivalDrop * arrival);
            var waiting = WaitingAlpha * Mathf.Clamp01((motion.Age - WaitingAt) / WaitingSeconds);
            _picture.SetAlpha(motion.SinceDocked >= 0f ? 1f : waiting);
        }

        private void SetGauge(float fill) => _gauge.SetLook(new Vector4(Mathf.Clamp01(fill), GaugeCells, 0f, 0f));

        private void Build(WeaponHudStyle style)
        {
            _face = RuntimeUi.Rect("Face", transform);
            RuntimeUi.Place(_face, _middle, _size, Vector2.zero);
            _glass = HudShape.Create("Glass", _face, style.Glass, CardMargin);
            _glass.color = UiPalette.Cooling;
            _glass.raycastTarget = true;
            RuntimeUi.Stretch(_glass.rectTransform);
            var tap = gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.targetGraphic = _glass;
            tap.onClick.AddListener(() => ReloadPressed?.Invoke());
            _slot = RuntimeUi.Rect("Slot", _face);
            RuntimeUi.Place(_slot, _middle, new Vector2(PictureWidth, 0f), new Vector2(-64f, 5f));
            _picture = new WeaponPicture(_slot, style, PictureWidth, ShadowBlur);
            _picture.Lift(PictureDepth, _shadowShift);
            _title = style.AddTitle("Title", _face, 14f, new Rect(50f, 22f, 116f, 26f));
            TextFit.InsideBox(_title, 8f);
            _ammo = style.AddTitle("Ammo", _face, 30f, new Rect(51f, -6f, 118f, 34f));
            TextFit.OneLine(_ammo, 14f);
            _gauge = HudShape.Create("Gauge", _face, style.Gauge, GaugeMargin);
            RuntimeUi.Place(_gauge.rectTransform, _middle, new Vector2(110f, 7f), new Vector2(46f, -28f));
        }
    }
}

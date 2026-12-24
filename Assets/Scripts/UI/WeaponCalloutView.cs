using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class WeaponCalloutView : MonoBehaviour
    {
        private const float PadSize = 196f;
        private const float PadCut = 69.6f;
        private const float PadMargin = 25f;
        private const float PadTilt = 64f;
        private const float PadHeight = 8f;
        private const float PadBody = 0.3f;
        private const float PadInSeconds = 0.3f;
        private const float PadStartScale = 0.35f;
        private const float PadOvershoot = 1.6f;
        private const float PadLeaveShrink = 0.3f;
        private const float LandingDecay = 6f;
        private const float LandingPulse = 0.9f;
        private const float RippleSeconds = 0.4f;
        private const float RippleGrowth = 0.42f;
        private const float RippleAlpha = 0.7f;
        private const float RipplePulse = 0.3f;
        private const float FadeInSeconds = 0.1f;
        private const float FadeOutSeconds = 0.2f;
        private const float WordsAt = 0.16f;
        private const float WordsSeconds = 0.12f;
        private const float WordsLeaveEarly = 0.1f;
        private const float WordsHeight = -60f;
        private const float WordsTurn = -14f;
        private const float CountAt = 0.2f;
        private const float CountSeconds = 0.3f;
        private const string CountFormat = "{0}";

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 _padSize = new Vector2(PadSize, PadSize);

        private Transform _place;
        private HudShape _pad;
        private HudShape _ripple;
        private RectTransform _words;
        private CanvasGroup _wordsFade;
        private TMP_Text _reason;
        private TMP_Text _title;
        private TMP_Text _count;
        private int _magazine;
        private int _shownCount = -1;

        public Transform Place => _place;

        public static WeaponCalloutView Create(Transform parent, Camera camera, Transform target)
        {
            var root = RuntimeUi.Rect("WeaponCallout", parent);
            RuntimeUi.Place(root, _middle, Vector2.zero, Vector2.zero);
            root.SetAsFirstSibling();
            root.gameObject.AddComponent<ScreenFollower>().Follow(camera, target);
            root.gameObject.AddComponent<Canvas>();
            var view = root.gameObject.AddComponent<WeaponCalloutView>();
            view.Build(WeaponHudStyle.Load());
            root.gameObject.SetActive(false);
            return view;
        }

        public void SetWeapon(WeaponChangeKind kind, string title)
        {
            var tint = WeaponChangeLook.ColorFor(kind);
            _reason.text = WeaponChangeLook.ReasonFor(kind);
            _reason.color = tint;
            _pad.color = tint;
            _ripple.color = tint;
            _title.text = title.ToUpperInvariant();
        }

        public void SetMagazine(int magazine)
        {
            _magazine = magazine;
            _count.color = magazine > 0 ? UiPalette.Normal : UiPalette.Overheat;
        }

        public void Render(WeaponSwapMotion motion)
        {
            if (motion.IsCalloutShown != gameObject.activeSelf)
            {
                gameObject.SetActive(motion.IsCalloutShown);
            }

            if (motion.IsCalloutShown)
            {
                RenderPad(motion);
                RenderRipple(motion);
                RenderWords(motion);
            }
        }

        private static void SetGlass(HudShape glass, float pulse, float body) =>
            glass.SetLook(new Vector4(PadCut, 0f, pulse, body));

        private void RenderPad(WeaponSwapMotion motion)
        {
            var leaving = Mathf.Clamp01(motion.SinceHold / FadeOutSeconds);
            var grown = SwapEase.Overshoot(motion.Age / PadInSeconds, PadOvershoot);
            var scale = Mathf.LerpUnclamped(PadStartScale, 1f, grown) * (1f - (PadLeaveShrink * leaving));
            var hit = motion.Flight < 1f ? 0f : LandingPulse * Mathf.Exp(-LandingDecay * motion.SinceLanding);
            SetGlass(_pad, hit, PadBody);
            _pad.SetAlpha(Mathf.Clamp01(motion.Age / FadeInSeconds) * (1f - leaving));
            _pad.transform.localScale = new Vector3(scale, scale, 1f);
            _pad.rectTransform.anchoredPosition = new Vector2(0f, PadHeight - motion.Dip);
        }

        private void RenderRipple(WeaponSwapMotion motion)
        {
            var share = motion.SinceLanding / RippleSeconds;
            var isShown = share > 0f && share < 1f;
            _ripple.enabled = isShown;
            if (isShown)
            {
                var scale = 1f + (RippleGrowth * SwapEase.Smooth(share));
                _ripple.SetAlpha(RippleAlpha * (1f - share));
                _ripple.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        private void RenderWords(WeaponSwapMotion motion)
        {
            var shown = Mathf.Clamp01((motion.Age - WordsAt) / WordsSeconds);
            var gone = Mathf.Clamp01((motion.SinceHold + WordsLeaveEarly) / WordsSeconds);
            _wordsFade.alpha = shown * (1f - gone);
            _words.anchoredPosition = new Vector2(0f, WordsHeight - motion.Dip);
            _words.localRotation = Quaternion.Euler(0f, WordsTurn + (motion.Sway * 0.5f), 0f);
            var count = Mathf.RoundToInt(_magazine * SwapEase.Smooth((motion.Age - CountAt) / CountSeconds));
            if (count != _shownCount)
            {
                _shownCount = count;
                _count.SetText(CountFormat, count);
            }
        }

        private HudShape AddGlass(string name, WeaponHudStyle style)
        {
            var glass = HudShape.Create(name, _place, style.Glass, PadMargin);
            RuntimeUi.Place(glass.rectTransform, _middle, _padSize, new Vector2(0f, PadHeight));
            glass.transform.localRotation = Quaternion.Euler(PadTilt, 0f, 0f);
            return glass;
        }

        private void Build(WeaponHudStyle style)
        {
            var place = RuntimeUi.Rect("Place", transform);
            RuntimeUi.Place(place, _middle, Vector2.zero, new Vector2(240f, 38f));
            _place = place;
            _ripple = AddGlass("Ripple", style);
            SetGlass(_ripple, RipplePulse, 0f);
            _pad = AddGlass("Pad", style);
            _words = RuntimeUi.Rect("Words", _place);
            RuntimeUi.Place(_words, _middle, _padSize, new Vector2(0f, WordsHeight));
            _wordsFade = _words.gameObject.AddComponent<CanvasGroup>();
            _reason = style.AddBody("Reason", _words, 19f, new Rect(-23f, 13f, 150f, 24f));
            TextFit.OneLine(_reason, 12f);
            _title = style.AddTitle("Title", _words, 26f, new Rect(-38f, -14f, 120f, 34f));
            TextFit.InsideBox(_title, 10f);
            _count = style.AddTitle("Count", _words, 37f, new Rect(66f, -8f, 80f, 46f));
            _count.alignment = TextAlignmentOptions.MidlineRight;
            TextFit.OneLine(_count, 18f);
        }
    }
}

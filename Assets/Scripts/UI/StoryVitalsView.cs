using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryVitalsView : MonoBehaviour
    {
        private const float CriticalRatio = 0.25f;
        private const float MidRatio = 0.5f;
        private const float FlashPeakAlpha = 0.5f;
        private const float FlashFadeSpeed = 2.4f;
        private const float CardWidth = 320f;
        private const float CardHeight = 88f;
        private const float Margin = 24f;
        private const float BorderPad = 1f;
        private const float TrimThickness = 2f;
        private const int HpSegments = 10;

        private static readonly Vector2 _topLeft = new Vector2(0f, 1f);
        private static readonly Color _borderLow = new Color32(242, 64, 51, 240);
        private static readonly Color _emeraldHpColor = new Color32(38, 232, 152, 255);
        private static readonly Color _amberHpColor = new Color32(255, 178, 26, 255);
        private static readonly Color _crimsonHpColor = new Color32(255, 59, 47, 255);
        private static readonly Color _shieldColor = new Color32(62, 215, 255, 255);
        private static readonly Color _labelMuted = new Color32(140, 194, 210, 240);

        private Image _border;
        private Image _topTrim;
        private Image _leftTrim;
        private Image _hpFill;
        private Image _shieldFill;
        private Image _flash;
        private TMP_Text _hpTag;
        private TMP_Text _hpValue;
        private TMP_Text _shieldLabel;
        private GameObject _shieldRow;
        private int _lastCurrent = -1;
        private int _lastMax = -1;
        private int _lastShield = -1;
        private float _flashAlpha;

        public static StoryVitalsView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("StoryVitals", parent);
            RuntimeUi.Place(root, _topLeft, new Vector2(CardWidth, CardHeight), new Vector2(Margin, -Margin));
            var view = root.gameObject.AddComponent<StoryVitalsView>();
            view.Build();
            return view;
        }

        public void SetVitals(int current, int max, int shield)
        {
            if (current < _lastCurrent && _lastCurrent >= 0)
            {
                _flashAlpha = FlashPeakAlpha;
                SetFlashColor(_flashAlpha);
            }

            if (current != _lastCurrent || max != _lastMax)
            {
                _lastCurrent = current;
                _lastMax = max;
                ApplyHealth(current, max);
            }

            if (shield != _lastShield)
            {
                _lastShield = shield;
                ApplyShield(shield, max);
            }
        }

        private static Image BuildBar(string name, Transform parent, float posY, float height)
        {
            var track = RuntimeUi.Panel(name, parent, UiPalette.GlassTrack);
            RuntimeUi.Place(
                track.rectTransform,
                _topLeft,
                new Vector2(CardWidth - 28f, height),
                new Vector2(14f, posY)
            );
            var fill = RuntimeUi.Panel("Fill", track.transform, Color.white);
            RuntimeUi.Stretch(fill.rectTransform);
            return fill;
        }

        private static Color ResolveHealthColor(float ratio)
        {
            if (ratio >= MidRatio)
            {
                return Color.Lerp(_amberHpColor, _emeraldHpColor, Mathf.InverseLerp(MidRatio, 1f, ratio));
            }

            if (ratio > CriticalRatio)
            {
                return Color.Lerp(_crimsonHpColor, _amberHpColor, Mathf.InverseLerp(CriticalRatio, MidRatio, ratio));
            }

            return _crimsonHpColor;
        }

        private void Update()
        {
            if (_flashAlpha <= 0f)
            {
                return;
            }

            _flashAlpha = Mathf.Max(0f, _flashAlpha - (FlashFadeSpeed * Time.unscaledDeltaTime));
            SetFlashColor(_flashAlpha);
        }

        private void SetFlashColor(float alpha)
        {
            _flash.color = new Color(_crimsonHpColor.r, _crimsonHpColor.g, _crimsonHpColor.b, alpha);
        }

        private void ApplyHealth(int current, int max)
        {
            var ratio = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;
            var isCritical = ratio > 0f && ratio < CriticalRatio;
            _hpValue.text = current + " / " + max;
            _hpValue.color = isCritical ? _crimsonHpColor : UiPalette.Normal;
            _hpTag.color = isCritical ? _crimsonHpColor : _labelMuted;
            _border.color = isCritical ? _borderLow : UiPalette.GlassBorder;
            var trimColor = isCritical ? _crimsonHpColor : UiPalette.GlassTrim;
            _topTrim.color = trimColor;
            _leftTrim.color = trimColor;
            _hpFill.color = ResolveHealthColor(ratio);
            UiFill.Set(_hpFill, ratio);
        }

        private void ApplyShield(int shield, int max)
        {
            var hasShield = shield > 0;
            _shieldRow.SetActive(hasShield);
            if (!hasShield)
            {
                return;
            }

            _shieldLabel.text = "SHIELD " + shield;
            var basis = Mathf.Max(1, Mathf.Max(max, shield));
            UiFill.Set(_shieldFill, Mathf.Clamp01((float)shield / basis));
        }

        private void Build()
        {
            _border = RuntimeUi.Panel("Border", transform, UiPalette.GlassBorder);
            RuntimeUi.Stretch(_border.rectTransform);
            var card = RuntimeUi.Panel("Card", _border.transform, UiPalette.GlassCard);
            RuntimeUi.Stretch(card.rectTransform, BorderPad, BorderPad);
            _topTrim = RuntimeUi.AddTopTrim(card.transform, TrimThickness, UiPalette.GlassTrim);
            _leftTrim = RuntimeUi.AddSideTrim(card.transform, false, TrimThickness, UiPalette.GlassTrim);
            BuildHealthRow(card.transform);
            BuildShieldRow(card.transform);
            _flash = RuntimeUi.Panel("Flash", card.transform, Color.clear);
            RuntimeUi.Stretch(_flash.rectTransform);
        }

        private void BuildHealthRow(Transform parent)
        {
            _hpTag = RuntimeUi.Label("HpTag", parent, "HP", 15f);
            _hpTag.fontStyle = FontStyles.Bold;
            _hpTag.color = _labelMuted;
            RuntimeUi.Place(_hpTag.rectTransform, _topLeft, new Vector2(56f, 22f), new Vector2(14f, -6f));
            _hpValue = RuntimeUi.Label("HpValue", parent, string.Empty, 22f);
            _hpValue.fontStyle = FontStyles.Bold;
            _hpValue.alignment = TextAlignmentOptions.MidlineRight;
            RuntimeUi.Place(_hpValue.rectTransform, Vector2.one, new Vector2(180f, 24f), new Vector2(-12f, -5f));
            _hpFill = BuildBar("HpBar", parent, -31f, 14f);
            _hpFill.color = _emeraldHpColor;
            RuntimeUi.AddSegments(_hpFill.transform.parent, HpSegments, UiPalette.GlassDivider);
        }

        private void BuildShieldRow(Transform parent)
        {
            var row = RuntimeUi.Rect("ShieldRow", parent);
            RuntimeUi.Stretch(row);
            _shieldRow = row.gameObject;
            _shieldLabel = RuntimeUi.Label("ShieldLabel", row, string.Empty, 13f);
            _shieldLabel.fontStyle = FontStyles.Bold;
            _shieldLabel.color = _shieldColor;
            RuntimeUi.Place(_shieldLabel.rectTransform, _topLeft, new Vector2(160f, 18f), new Vector2(14f, -50f));
            _shieldFill = BuildBar("ShieldBar", row, -69f, 7f);
            _shieldFill.color = _shieldColor;
            _shieldRow.SetActive(false);
        }
    }
}

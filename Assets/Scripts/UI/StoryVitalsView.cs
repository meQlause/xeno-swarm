using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryVitalsView : MonoBehaviour
    {
        private const float LowRatio = 0.3f;
        private const float HighRatio = 0.75f;
        private const float FlashPeakAlpha = 0.5f;
        private const float FlashFadeSpeed = 2.4f;
        private const float CardWidth = 340f;
        private const float CardHeight = 98f;
        private const float Margin = 24f;
        private const float BorderPad = 2f;
        private const float StripeWidth = 4f;

        private static readonly Color _borderNormal = new Color(0.16f, 0.3f, 0.36f, 0.95f);
        private static readonly Color _borderLow = new Color(0.95f, 0.25f, 0.2f, 0.95f);
        private static readonly Color _cardColor = new Color(0.05f, 0.08f, 0.11f, 0.9f);
        private static readonly Color _accentColor = new Color(0.24f, 0.96f, 1f, 0.95f);
        private static readonly Color _trackColor = new Color(0.11f, 0.16f, 0.21f, 1f);
        private static readonly Color _fullHpColor = new Color(0.18f, 0.92f, 0.62f, 1f);
        private static readonly Color _midHpColor = new Color(1f, 0.7f, 0.1f, 1f);
        private static readonly Color _lowHpColor = new Color(1f, 0.23f, 0.18f, 1f);
        private static readonly Color _shieldColor = new Color(0.25f, 0.66f, 1f, 1f);
        private static readonly Color _labelMuted = new Color(0.62f, 0.76f, 0.82f, 1f);

        private Image _border;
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
            RuntimeUi.Place(
                root,
                new Vector2(0f, 1f),
                new Vector2(CardWidth, CardHeight),
                new Vector2(Margin, -Margin)
            );
            var view = root.gameObject.AddComponent<StoryVitalsView>();
            view.Build();
            return view;
        }

        public void SetVitals(int current, int max, int shield)
        {
            if (current < _lastCurrent && _lastCurrent >= 0)
            {
                TriggerFlash();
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
            var track = RuntimeUi.Panel(name, parent, _trackColor);
            RuntimeUi.Place(
                track.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(CardWidth - 34f, height),
                new Vector2(16f, posY)
            );
            var fill = RuntimeUi.Panel("Fill", track.transform, Color.white);
            RuntimeUi.Stretch(fill.rectTransform);
            return fill;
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

        private void TriggerFlash()
        {
            _flashAlpha = FlashPeakAlpha;
            SetFlashColor(_flashAlpha);
        }

        private void SetFlashColor(float alpha)
        {
            _flash.color = new Color(_lowHpColor.r, _lowHpColor.g, _lowHpColor.b, alpha);
        }

        private void ApplyHealth(int current, int max)
        {
            var ratio = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;
            var isLow = ratio > 0f && ratio < LowRatio;
            _hpValue.text = current + " / " + max;
            _hpValue.color = isLow ? _lowHpColor : UiPalette.Normal;
            _hpTag.color = isLow ? _lowHpColor : _labelMuted;
            _border.color = isLow ? _borderLow : _borderNormal;
            _hpFill.color =
                ratio <= LowRatio
                    ? _lowHpColor
                    : Color.Lerp(_midHpColor, _fullHpColor, Mathf.InverseLerp(LowRatio, HighRatio, ratio));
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
            _border = RuntimeUi.Panel("Border", transform, _borderNormal);
            RuntimeUi.Stretch(_border.rectTransform);
            var card = RuntimeUi.Panel("Card", _border.transform, _cardColor);
            RuntimeUi.Stretch(card.rectTransform, BorderPad, BorderPad);
            var stripe = RuntimeUi.Panel("Stripe", card.transform, _accentColor);
            RuntimeUi.Place(stripe.rectTransform, Vector2.zero, new Vector2(StripeWidth, 0f), Vector2.zero);
            stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
            BuildHealthRow(card.transform);
            BuildShieldRow(card.transform);
            _flash = RuntimeUi.Panel(
                "Flash",
                card.transform,
                new Color(_lowHpColor.r, _lowHpColor.g, _lowHpColor.b, 0f)
            );
            RuntimeUi.Stretch(_flash.rectTransform);
        }

        private void BuildHealthRow(Transform parent)
        {
            _hpTag = RuntimeUi.Label("HpTag", parent, "HP", 18f);
            _hpTag.fontStyle = FontStyles.Bold;
            _hpTag.color = _labelMuted;
            RuntimeUi.Place(_hpTag.rectTransform, new Vector2(0f, 1f), new Vector2(60f, 24f), new Vector2(16f, -10f));
            _hpValue = RuntimeUi.Label("HpValue", parent, string.Empty, 24f);
            _hpValue.fontStyle = FontStyles.Bold;
            _hpValue.alignment = TextAlignmentOptions.MidlineRight;
            RuntimeUi.Place(_hpValue.rectTransform, Vector2.one, new Vector2(200f, 28f), new Vector2(-14f, -8f));
            _hpFill = BuildBar("HpBar", parent, -38f, 14f);
            _hpFill.color = _fullHpColor;
        }

        private void BuildShieldRow(Transform parent)
        {
            var row = RuntimeUi.Rect("ShieldRow", parent);
            RuntimeUi.Stretch(row);
            _shieldRow = row.gameObject;
            _shieldLabel = RuntimeUi.Label("ShieldLabel", row, string.Empty, 16f);
            _shieldLabel.fontStyle = FontStyles.Bold;
            _shieldLabel.color = _shieldColor;
            RuntimeUi.Place(
                _shieldLabel.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(160f, 20f),
                new Vector2(16f, -58f)
            );
            _shieldFill = BuildBar("ShieldBar", row, -78f, 8f);
            _shieldFill.color = _shieldColor;
            _shieldRow.SetActive(false);
        }
    }
}

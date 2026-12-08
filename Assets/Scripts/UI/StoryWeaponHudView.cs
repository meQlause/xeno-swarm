using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryWeaponHudView : MonoBehaviour
    {
        private const float CardWidth = 310f;
        private const float CardHeight = 124f;
        private const float PosX = -370f;
        private const float PosY = 24f;
        private const float BorderPad = 2f;
        private const float StripeWidth = 4f;
        private const int LowDenominator = 4;

        private static readonly Color _borderColor = new Color(0.18f, 0.31f, 0.38f, 0.95f);
        private static readonly Color _cardColor = new Color(0.05f, 0.08f, 0.11f, 0.9f);
        private static readonly Color _accentColor = new Color(1f, 0.58f, 0.16f, 0.95f);
        private static readonly Color _buttonColor = new Color(0.15f, 0.25f, 0.32f, 0.95f);
        private static readonly Color _trackColor = new Color(0.11f, 0.16f, 0.21f, 1f);
        private static readonly Color _chargeColor = new Color(0.24f, 0.96f, 1f, 1f);
        private static readonly Color _reloadColor = new Color(1f, 0.72f, 0.2f, 1f);
        private static readonly Color _titleColor = new Color(0.76f, 0.9f, 0.95f, 1f);

        private TMP_Text _title;
        private TMP_Text _ammo;
        private TMP_Text _status;
        private Button _swap;
        private GameObject _chargeRoot;
        private Image _chargeFill;
        private string _lastTitle;
        private bool _lastHasHeavy;
        private int _lastMagazine = -1;
        private int _lastReserve = -1;
        private int _lastMagazineSize = -1;

        public event Action SwapPressed;

        public static StoryWeaponHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("StoryWeaponHud", parent);
            RuntimeUi.Place(root, new Vector2(1f, 0f), new Vector2(CardWidth, CardHeight), new Vector2(PosX, PosY));
            var view = root.gameObject.AddComponent<StoryWeaponHudView>();
            view.Build();
            return view;
        }

        public void SetWeapon(string title, bool hasHeavy)
        {
            if (title != _lastTitle)
            {
                _lastTitle = title;
                _title.text = title.ToUpperInvariant();
            }

            if (hasHeavy != _lastHasHeavy || _swap.gameObject.activeSelf != hasHeavy)
            {
                _lastHasHeavy = hasHeavy;
                _swap.gameObject.SetActive(hasHeavy);
            }
        }

        public void SetAmmo(int magazine, int reserve, int magazineSize)
        {
            if (magazine == _lastMagazine && reserve == _lastReserve && magazineSize == _lastMagazineSize)
            {
                return;
            }

            _lastMagazine = magazine;
            _lastReserve = reserve;
            _lastMagazineSize = magazineSize;
            _ammo.text = magazine + " / " + reserve;
            var isLow = magazine <= 0 || (magazineSize > 0 && magazine * LowDenominator <= magazineSize);
            _ammo.color = isLow ? UiPalette.Overheat : UiPalette.Normal;
        }

        public void SetStatus(string text, bool isAlert)
        {
            _status.text = text;
            _status.color = isAlert ? UiPalette.Overheat : _reloadColor;
        }

        public void ShowCharge(bool isVisible)
        {
            _chargeRoot.SetActive(isVisible);
        }

        public void SetCharge(float fill)
        {
            UiFill.Set(_chargeFill, fill);
        }

        private void Build()
        {
            var border = RuntimeUi.Panel("Border", transform, _borderColor);
            RuntimeUi.Stretch(border.rectTransform);
            var card = RuntimeUi.Panel("Card", border.transform, _cardColor);
            RuntimeUi.Stretch(card.rectTransform, BorderPad, BorderPad);
            var stripe = RuntimeUi.Panel("Stripe", card.transform, _accentColor);
            RuntimeUi.Place(stripe.rectTransform, Vector2.zero, new Vector2(StripeWidth, 0f), Vector2.zero);
            stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
            BuildHeader(card.transform);
            BuildAmmo(card.transform);
            BuildCharge(card.transform);
        }

        private void BuildHeader(Transform parent)
        {
            _title = RuntimeUi.Label("Title", parent, string.Empty, 19f);
            _title.fontStyle = FontStyles.Bold;
            _title.color = _titleColor;
            RuntimeUi.Place(_title.rectTransform, new Vector2(0f, 1f), new Vector2(190f, 26f), new Vector2(16f, -10f));
            _swap = RuntimeUi.Button("Swap", parent, _buttonColor, "SWAP");
            RuntimeUi.Place(
                _swap.GetComponent<RectTransform>(),
                Vector2.one,
                new Vector2(86f, 32f),
                new Vector2(-10f, -8f)
            );
            _swap.GetComponentInChildren<TMP_Text>().fontSize = 17f;
            _swap.onClick.AddListener(() => SwapPressed?.Invoke());
            _swap.gameObject.SetActive(false);
        }

        private void BuildAmmo(Transform parent)
        {
            _ammo = RuntimeUi.Label("Ammo", parent, string.Empty, 40f);
            _ammo.fontStyle = FontStyles.Bold;
            _ammo.color = UiPalette.Normal;
            RuntimeUi.Place(_ammo.rectTransform, new Vector2(0f, 1f), new Vector2(175f, 48f), new Vector2(16f, -42f));
            _status = RuntimeUi.Label("Status", parent, string.Empty, 18f);
            _status.fontStyle = FontStyles.Bold;
            _status.alignment = TextAlignmentOptions.MidlineRight;
            RuntimeUi.Place(_status.rectTransform, Vector2.one, new Vector2(120f, 26f), new Vector2(-12f, -56f));
        }

        private void BuildCharge(Transform parent)
        {
            var track = RuntimeUi.Panel("Charge", parent, _trackColor);
            RuntimeUi.Place(
                track.rectTransform,
                Vector2.zero,
                new Vector2(CardWidth - 32f, 10f),
                new Vector2(16f, 12f)
            );
            _chargeFill = RuntimeUi.Panel("Fill", track.transform, _chargeColor);
            RuntimeUi.Stretch(_chargeFill.rectTransform);
            _chargeRoot = track.gameObject;
            _chargeRoot.SetActive(false);
        }
    }
}

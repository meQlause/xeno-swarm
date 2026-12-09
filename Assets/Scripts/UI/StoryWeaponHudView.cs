using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryWeaponHudView : MonoBehaviour
    {
        private const float CardWidth = 280f;
        private const float CardHeight = 110f;
        private const float PosX = -560f;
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
        private static readonly Color _categoryColor = new Color(0.38f, 0.84f, 0.94f, 0.95f);

        private TMP_Text _category;
        private TMP_Text _title;
        private TMP_Text _ammo;
        private TMP_Text _status;
        private Button _swap;
        private GameObject _chargeRoot;
        private Image _chargeFill;
        private GameObject _reloadRoot;
        private Image _reloadFill;
        private string _lastCategory;
        private string _lastTitle;
        private bool _lastHasHeavy;
        private int _lastMagazine = -1;
        private int _lastReserve = -1;
        private int _lastMagazineSize = -1;

        public event Action SwapPressed;

        public event Action ReloadPressed;

        public static StoryWeaponHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("StoryWeaponHud", parent);
            RuntimeUi.Place(root, new Vector2(1f, 0f), new Vector2(CardWidth, CardHeight), new Vector2(PosX, PosY));
            var view = root.gameObject.AddComponent<StoryWeaponHudView>();
            view.Build();
            return view;
        }

        public void SetCategory(string category)
        {
            var next = string.IsNullOrEmpty(category) ? string.Empty : category.ToUpperInvariant();
            if (next == _lastCategory)
            {
                return;
            }

            _lastCategory = next;
            _category.text = next;
            _category.gameObject.SetActive(next.Length > 0);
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

        public void SetReloadProgress(float progress)
        {
            var clamped = Mathf.Clamp01(progress);
            var isVisible = clamped > 0f;
            if (_reloadRoot.activeSelf != isVisible)
            {
                _reloadRoot.SetActive(isVisible);
            }

            if (isVisible)
            {
                UiFill.Set(_reloadFill, clamped);
            }
        }

        public void ShowCharge(bool isVisible)
        {
            _chargeRoot.SetActive(isVisible);
        }

        public void SetCharge(float fill)
        {
            UiFill.Set(_chargeFill, fill);
        }

        private static Image BuildBar(Transform parent, string name, float posY, float height)
        {
            var track = RuntimeUi.Panel(name, parent, _trackColor);
            var size = new Vector2(CardWidth - 28f, height);
            RuntimeUi.Place(track.rectTransform, Vector2.zero, size, new Vector2(14f, posY));
            var fill = RuntimeUi.Panel("Fill", track.transform, Color.white);
            RuntimeUi.Stretch(fill.rectTransform);
            track.gameObject.SetActive(false);
            return fill;
        }

        private void Build()
        {
            var border = RuntimeUi.Panel("Border", transform, _borderColor);
            RuntimeUi.Stretch(border.rectTransform);
            var card = RuntimeUi.Panel("Card", border.transform, _cardColor);
            RuntimeUi.Stretch(card.rectTransform, BorderPad, BorderPad);
            card.raycastTarget = true;
            var tap = card.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.targetGraphic = card;
            tap.onClick.AddListener(() => ReloadPressed?.Invoke());
            var stripe = RuntimeUi.Panel("Stripe", card.transform, _accentColor);
            RuntimeUi.Place(stripe.rectTransform, Vector2.zero, new Vector2(StripeWidth, 0f), Vector2.zero);
            stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
            BuildHeader(card.transform);
            BuildAmmo(card.transform);
            _chargeFill = BuildBar(card.transform, "Charge", 14f, 8f);
            _chargeFill.color = _chargeColor;
            _chargeRoot = _chargeFill.transform.parent.gameObject;
            _reloadFill = BuildBar(card.transform, "Reload", 5f, 6f);
            _reloadFill.color = _reloadColor;
            _reloadRoot = _reloadFill.transform.parent.gameObject;
        }

        private void BuildHeader(Transform parent)
        {
            var topLeft = new Vector2(0f, 1f);
            _category = RuntimeUi.Label("Category", parent, string.Empty, 13f);
            _category.fontStyle = FontStyles.Bold;
            _category.color = _categoryColor;
            RuntimeUi.Place(_category.rectTransform, topLeft, new Vector2(165f, 16f), new Vector2(14f, -6f));
            _category.gameObject.SetActive(false);
            _title = RuntimeUi.Label("Title", parent, string.Empty, 18f);
            _title.fontStyle = FontStyles.Bold;
            _title.color = _titleColor;
            RuntimeUi.Place(_title.rectTransform, topLeft, new Vector2(170f, 24f), new Vector2(14f, -22f));
            _swap = RuntimeUi.Button("Swap", parent, _buttonColor, "SWAP");
            var swapRect = (RectTransform)_swap.transform;
            RuntimeUi.Place(swapRect, Vector2.one, new Vector2(76f, 30f), new Vector2(-8f, -8f));
            _swap.GetComponentInChildren<TMP_Text>().fontSize = 15f;
            _swap.onClick.AddListener(() => SwapPressed?.Invoke());
            _swap.gameObject.SetActive(false);
        }

        private void BuildAmmo(Transform parent)
        {
            _ammo = RuntimeUi.Label("Ammo", parent, string.Empty, 36f);
            _ammo.fontStyle = FontStyles.Bold;
            _ammo.color = UiPalette.Normal;
            RuntimeUi.Place(_ammo.rectTransform, new Vector2(0f, 1f), new Vector2(155f, 42f), new Vector2(14f, -48f));
            _status = RuntimeUi.Label("Status", parent, string.Empty, 16f);
            _status.fontStyle = FontStyles.Bold;
            _status.alignment = TextAlignmentOptions.MidlineRight;
            RuntimeUi.Place(_status.rectTransform, Vector2.one, new Vector2(110f, 24f), new Vector2(-10f, -58f));
        }
    }
}

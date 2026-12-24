using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryWeaponHudView : MonoBehaviour
    {
        private const float CardWidth = 280f;
        private const int LowDenominator = 4;
        private const int AmmoSegments = 8;
        private const float MinimumFontSize = 7f;

        private static readonly Vector2 _topLeft = new Vector2(0f, 1f);
        private static readonly Color _pillColor = new Color32(20, 62, 78, 225);
        private static readonly Color _buttonColor = new Color32(18, 48, 62, 235);
        private static readonly Color _ammoCyanColor = new Color32(62, 224, 248, 255);
        private static readonly Color _ammoAmberColor = new Color32(255, 178, 26, 255);
        private static readonly Color _categoryColor = new Color32(138, 240, 255, 255);

        private GameObject _categoryPill;
        private TMP_Text _category;
        private TMP_Text _title;
        private TMP_Text _ammo;
        private TMP_Text _status;
        private Button _swap;
        private Image _ammoFill;
        private GameObject _chargeRoot;
        private Image _chargeFill;
        private GameObject _reloadRoot;
        private Image _reloadFill;
        private string _lastCategory;
        private string _lastTitle;
        private int _lastMagazine = -1;
        private int _lastReserve = -1;
        private int _lastMagazineSize = -1;

        public event Action SwapPressed;
        public event Action ReloadPressed;

        public static StoryWeaponHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("StoryWeaponHud", parent);
            RuntimeUi.Place(root, new Vector2(1f, 0f), new Vector2(CardWidth, 110f), new Vector2(-560f, 24f));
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
            var hasText = next.Length > 0;
            _category.gameObject.SetActive(hasText);
            _categoryPill.SetActive(hasText);
        }

        public void SetWeapon(string title, bool hasHeavy)
        {
            if (title != _lastTitle)
            {
                _lastTitle = title;
                _title.text = title.ToUpperInvariant();
            }

            _swap.gameObject.SetActive(hasHeavy);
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
            _ammo.text = magazine + " <size=60%><color=#7CA2B4>/ " + reserve + "</color></size>";
            ApplyAmmoGauge(magazine, magazineSize);
        }

        public void SetStatus(string text, bool isAlert)
        {
            _status.text = text;
            _status.color = isAlert ? UiPalette.Overheat : UiPalette.Cooling;
        }

        public void SetReloadProgress(float progress)
        {
            var clamped = Mathf.Clamp01(progress);
            _reloadRoot.SetActive(clamped > 0f);
            if (clamped > 0f)
            {
                UiFill.Set(_reloadFill, clamped);
            }
        }

        public void ShowCharge(bool isVisible) => _chargeRoot.SetActive(isVisible);

        public void SetCharge(float fill) => UiFill.Set(_chargeFill, fill);

        private static Image BuildBar(Transform parent, string name, float posY, float height)
        {
            var track = RuntimeUi.Panel(name, parent, UiPalette.GlassTrack);
            var size = new Vector2(CardWidth - 24f, height);
            RuntimeUi.Place(track.rectTransform, Vector2.zero, size, new Vector2(12f, posY));
            var fill = RuntimeUi.Panel("Fill", track.transform, Color.white);
            RuntimeUi.Stretch(fill.rectTransform);
            return fill;
        }

        private static TMP_Text MakeLabel(Transform parent, string name, float size, Color color)
        {
            var label = RuntimeUi.Label(name, parent, string.Empty, size);
            label.fontStyle = FontStyles.Bold;
            label.color = color;
            TextFit.OneLine(label, MinimumFontSize);
            return label;
        }

        private void ApplyAmmoGauge(int magazine, int magazineSize)
        {
            var isEmpty = magazine <= 0;
            var isLow = !isEmpty && magazineSize > 0 && magazine * LowDenominator <= magazineSize;
            _ammo.color = isEmpty || isLow ? UiPalette.Overheat : UiPalette.Normal;
            var gaugeColor = isLow ? _ammoAmberColor : _ammoCyanColor;
            _ammoFill.color = isEmpty ? UiPalette.Overheat : gaugeColor;
            UiFill.Set(_ammoFill, magazineSize > 0 ? Mathf.Clamp01((float)magazine / magazineSize) : 0f);
        }

        private void Build()
        {
            var border = RuntimeUi.Panel("Border", transform, UiPalette.GlassBorder);
            RuntimeUi.Stretch(border.rectTransform);
            var card = RuntimeUi.Panel("Card", border.transform, UiPalette.GlassCard);
            RuntimeUi.Stretch(card.rectTransform, 1f, 1f);
            card.raycastTarget = true;
            var tap = card.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.targetGraphic = card;
            tap.onClick.AddListener(() => ReloadPressed?.Invoke());
            RuntimeUi.AddTopTrim(card.transform, 2f, UiPalette.GlassTrim);
            RuntimeUi.AddSideTrim(card.transform, true, 2f, UiPalette.GlassTrim);
            BuildHeader(card.transform);
            BuildAmmoAndBars(card.transform);
        }

        private void BuildHeader(Transform parent)
        {
            var pill = RuntimeUi.Panel("CategoryPill", parent, _pillColor);
            RuntimeUi.Place(pill.rectTransform, _topLeft, new Vector2(104f, 18f), new Vector2(12f, -8f));
            _categoryPill = pill.gameObject;
            _categoryPill.SetActive(false);
            _category = MakeLabel(parent, "Category", 11f, _categoryColor);
            _category.alignment = TextAlignmentOptions.Center;
            RuntimeUi.Place(_category.rectTransform, _topLeft, new Vector2(104f, 18f), new Vector2(12f, -8f));
            _category.gameObject.SetActive(false);
            _title = MakeLabel(parent, "Title", 16f, UiPalette.Normal);
            RuntimeUi.Place(_title.rectTransform, _topLeft, new Vector2(168f, 22f), new Vector2(12f, -27f));
            _swap = RuntimeUi.Button("Swap", parent, _buttonColor, "SWAP");
            var swapRect = (RectTransform)_swap.transform;
            RuntimeUi.Place(swapRect, Vector2.one, new Vector2(74f, 28f), new Vector2(-10f, -10f));
            RuntimeUi.AddTopTrim(_swap.transform, 1.5f, UiPalette.GlassTrim);
            var swapText = _swap.GetComponentInChildren<TMP_Text>();
            swapText.fontSize = 13f;
            swapText.color = UiPalette.Normal;
            _swap.onClick.AddListener(() => SwapPressed?.Invoke());
            _swap.gameObject.SetActive(false);
        }

        private void BuildAmmoAndBars(Transform parent)
        {
            _ammo = MakeLabel(parent, "Ammo", 28f, UiPalette.Normal);
            RuntimeUi.Place(_ammo.rectTransform, _topLeft, new Vector2(156f, 34f), new Vector2(12f, -49f));
            _status = MakeLabel(parent, "Status", 13f, UiPalette.Cooling);
            _status.alignment = TextAlignmentOptions.MidlineRight;
            RuntimeUi.Place(_status.rectTransform, Vector2.one, new Vector2(108f, 22f), new Vector2(-12f, -54f));
            _ammoFill = BuildBar(parent, "AmmoGauge", 14f, 8f);
            _ammoFill.color = _ammoCyanColor;
            RuntimeUi.AddSegments(_ammoFill.transform.parent, AmmoSegments, UiPalette.GlassDivider);
            _chargeFill = BuildBar(parent, "Charge", 25f, 5f);
            _chargeFill.color = UiPalette.Cooling;
            _chargeRoot = _chargeFill.transform.parent.gameObject;
            _chargeRoot.SetActive(false);
            _reloadFill = BuildBar(parent, "Reload", 3f, 4f);
            _reloadFill.color = UiPalette.Cooling;
            _reloadRoot = _reloadFill.transform.parent.gameObject;
            _reloadRoot.SetActive(false);
        }
    }
}

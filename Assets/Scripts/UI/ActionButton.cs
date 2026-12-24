using ALS.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float CountedSeconds = 1f;
        private const float WholeSecondsFrom = 10f;
        private const float SecondsPerTenth = 0.1f;
        private const string TenthsFormat = "{0:1}";
        private const string WholeFormat = "{0}";
        private const string BadgeFormat = "{0}";

        [SerializeField]
        private ButtonLook _look;

        private ButtonBody _body;
        private ButtonMotion _motion;
        private AbilityCharge _charge;
        private int _shownTenths = -1;
        private bool _isStocked = true;

        public static ActionButton Create(RectTransform area, ButtonLook look)
        {
            var button = area.gameObject.AddComponent<ActionButton>();
            button._look = look;
            button.Build();
            return button;
        }

        public void SetIcon(Sprite sprite)
        {
            Build();
            _body.Mark.sprite = sprite;
            _body.IconShadow.sprite = sprite;
        }

        public void SetCharge(AbilityCharge charge)
        {
            Build();
            var wasReady = _charge.IsReady;
            _charge = charge;
            _body.Shade.fillAmount = charge.Sweep;
            _body.Rim.fillAmount = 1f - charge.Sweep;
            ShowSeconds(charge);
            if (charge.UsesLeft > 0)
            {
                ShowBadge(charge.UsesLeft, charge.UsesLeft > 1 || !charge.IsReady);
            }

            if (wasReady == charge.IsReady)
            {
                return;
            }

            Refresh();
            if (charge.IsReady && _isStocked)
            {
                _motion.PlayReady(charge.TotalSeconds >= CountedSeconds);
            }
        }

        public void SetStock(int count, string reason)
        {
            Build();
            _isStocked = reason.Length == 0;
            _body.Reason.text = reason;
            ShowBadge(count, true);
            Refresh();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_isStocked && _charge.CanUse)
            {
                _motion.Press();
                return;
            }

            _motion.Deny();
        }

        public void OnPointerUp(PointerEventData eventData) => _motion.Release();

        private void Start() => Build();

        private void OnDisable() => _motion?.Settle();

        private void Build()
        {
            if (_body != null)
            {
                return;
            }

            var source = ButtonArtSource.For(transform);
            _body = new ButtonBody((RectTransform)transform, source.Art, source.Skin, _look);
            _motion = new ButtonMotion(_body, _look.Accent);
            _body.Shade.fillAmount = 0f;
            _body.Badge.enabled = false;
            ShowSeconds(_charge);
            Refresh();
        }

        private void Refresh()
        {
            _motion.SetLit(_isStocked);
            _body.Mark.color = _isStocked && _charge.IsReady ? UiPalette.Normal : UiPalette.Locked;
        }

        private void ShowBadge(int count, bool isShown)
        {
            _body.Badge.enabled = isShown;
            if (isShown)
            {
                _body.Badge.SetText(BadgeFormat, count);
                _body.Badge.color = count > 0 ? _look.Accent : UiPalette.Overheat;
            }
        }

        private void ShowSeconds(AbilityCharge charge)
        {
            var isCounted = !charge.IsReady && charge.TotalSeconds >= CountedSeconds;
            var tenths = isCounted ? Mathf.CeilToInt(charge.SecondsLeft / SecondsPerTenth) : 0;
            if (tenths == _shownTenths)
            {
                return;
            }

            _shownTenths = tenths;
            _body.Count.enabled = isCounted;
            var isWhole = charge.SecondsLeft >= WholeSecondsFrom;
            var shown = isWhole ? Mathf.Ceil(charge.SecondsLeft) : tenths * SecondsPerTenth;
            _body.Count.SetText(isWhole ? WholeFormat : TenthsFormat, shown);
        }
    }
}

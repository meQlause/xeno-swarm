using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ALS.UI
{
    public class ControlHint : MonoBehaviour, IPointerDownHandler
    {
        private const string KeyPrefix = "ControlHint.";
        private const float TextSize = 24f;
        private const float LeaveSeconds = 0.25f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        private RectTransform _chip;
        private string _key;

        public static void Attach(GameObject control, RectTransform anchor, string text, Rect area)
        {
            var key = KeyPrefix + text;
            if (PlayerPrefs.GetInt(key, 0) != 0)
            {
                return;
            }

            var label = SkinParts.Chip("Hint", anchor, HudSkin.Load(), TextSize);
            label.text = text;
            var hint = control.AddComponent<ControlHint>();
            hint._key = key;
            hint._chip = (RectTransform)label.transform.parent;
            RuntimeUi.Place(hint._chip, _middle, area.size, area.position);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_chip == null)
            {
                return;
            }

            PlayerPrefs.SetInt(_key, 1);
            _chip.DOScale(0f, LeaveSeconds).SetEase(Ease.InBack).SetUpdate(true);
            Destroy(_chip.gameObject, LeaveSeconds);
            _chip = null;
        }

        private void OnDestroy() => _chip.DOKill();
    }
}

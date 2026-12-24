using UnityEngine;
using UnityEngine.EventSystems;

namespace ALS.UI
{
    public class StickView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField]
        private RectTransform _baseRect;

        [SerializeField]
        private RectTransform _arrow;

        [SerializeField]
        private CanvasGroup _baseGroup;

        private bool _isHeld;
        private bool _isFresh;

        public RectTransform Base => _baseRect;

        public bool IsAim => _arrow != null;

        public void OnPointerDown(PointerEventData eventData)
        {
            _isHeld = true;
            _isFresh = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isHeld = false;
        }

        private void LateUpdate()
        {
            if (!_isHeld || _isFresh)
            {
                _baseRect.position = transform.position;
            }

            _isFresh = false;
            _baseGroup.alpha = _isHeld ? 1 : 0.5f;
            if (_arrow)
            {
                PointArrow();
            }
        }

        private void PointArrow()
        {
            Vector2 offset = _baseRect.InverseTransformPoint(transform.position);
            _arrow.gameObject.SetActive(_isHeld && offset.sqrMagnitude > 400);
            _arrow.localPosition = offset.normalized * 140;
            _arrow.localRotation = Quaternion.Euler(0, 0, (Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg) - 90);
        }
    }
}

using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ALS.UI
{
    public class PressFeel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float PressSeconds = 0.05f;
        private const float ReleaseSeconds = 0.2f;
        private const float PressScale = 0.95f;

        public static void Attach(Button button, HudSkin skin)
        {
            var image = (Image)button.targetGraphic;
            button.transition = Selectable.Transition.SpriteSwap;
            var state = button.spriteState;
            state.pressedSprite = skin.ButtonPressed;
            button.spriteState = state;
            image.type = Image.Type.Sliced;
            button.gameObject.AddComponent<PressFeel>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(PressScale, PressSeconds).SetUpdate(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(1f, ReleaseSeconds).SetEase(Ease.OutBack).SetUpdate(true);
        }

        private void OnDisable()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
        }
    }
}

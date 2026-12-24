using DG.Tweening;
using UnityEngine;

namespace ALS.UI
{
    public class ButtonMotion
    {
        private const float PressSeconds = 0.05f;
        private const float ReleaseSeconds = 0.22f;
        private const float PressScale = 0.88f;
        private const float PressLight = 0.42f;
        private const float ReadySeconds = 0.5f;
        private const float ReadyScale = 1.45f;
        private const float ReadyPunch = 1.14f;
        private const float DenySeconds = 0.24f;
        private const float DenyShift = 7f;
        private const int DenyShakes = 18;
        private const float DimAlpha = 0.35f;

        private readonly ButtonBody _body;
        private readonly Color _accent;
        private bool _isLit = true;

        public ButtonMotion(ButtonBody body, Color accent)
        {
            _body = body;
            _accent = accent;
        }

        public void SetLit(bool isLit)
        {
            _isLit = isLit;
            _body.Rim.color = Faded(_accent, RimAlpha());
        }

        public void Press()
        {
            Settle();
            _body.Whole.DOScale(PressScale, PressSeconds).SetUpdate(true);
            _body.Light.color = Faded(_accent, PressLight);
            _body.Rim.color = Color.white;
        }

        public void Release()
        {
            _body.Whole.DOKill();
            _body.Whole.DOScale(1f, ReleaseSeconds).SetEase(Ease.OutBack).SetUpdate(true);
            _body.Light.DOFade(0f, ReleaseSeconds).SetUpdate(true);
            _body.Rim.color = Faded(_accent, RimAlpha());
        }

        public void PlayReady(bool isLoud)
        {
            Settle();
            _body.Whole.localScale = Vector3.one * ReadyPunch;
            _body.Whole.DOScale(1f, ReleaseSeconds).SetEase(Ease.OutBack).SetUpdate(true);
            if (!isLoud)
            {
                return;
            }

            _body.Light.color = Faded(_accent, PressLight);
            _body.Light.DOFade(0f, ReadySeconds).SetUpdate(true);
            _body.Flash.color = Color.Lerp(_accent, Color.white, 0.5f);
            _body.Flash.transform.DOScale(ReadyScale, ReadySeconds).SetEase(Ease.OutCubic).SetUpdate(true);
            _body.Flash.DOFade(0f, ReadySeconds).SetEase(Ease.InQuad).SetUpdate(true);
        }

        public void Deny()
        {
            Settle();
            _body.Rim.color = UiPalette.Overheat;
            _body.Rim.DOColor(Faded(_accent, RimAlpha()), DenySeconds).SetEase(Ease.InQuad).SetUpdate(true);
            _body.Whole.DOPunchAnchorPos(new Vector2(DenyShift, 0f), DenySeconds, DenyShakes).SetUpdate(true);
        }

        public void Settle()
        {
            _body.Whole.DOKill();
            _body.Light.DOKill();
            _body.Rim.DOKill();
            _body.Flash.DOKill();
            _body.Flash.transform.DOKill();
            _body.Whole.localScale = Vector3.one;
            _body.Whole.anchoredPosition = Vector2.zero;
            _body.Flash.transform.localScale = Vector3.one;
            _body.Flash.color = Color.clear;
            _body.Light.color = Faded(_accent, 0f);
            _body.Rim.color = Faded(_accent, RimAlpha());
        }

        private static Color Faded(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

        private float RimAlpha() => _isLit ? 1f : DimAlpha;
    }
}

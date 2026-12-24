using UnityEngine;

namespace ALS.UI
{
    public class WeaponPicture
    {
        private const float HeightShare = 0.625f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        private readonly RectTransform _root;
        private readonly HudShape _shadow;
        private readonly HudShape _picture;

        public WeaponPicture(Transform parent, WeaponHudStyle style, float width, float shadowBlur)
        {
            _root = RuntimeUi.Rect("Weapon", parent);
            RuntimeUi.Place(_root, _middle, new Vector2(width, width * HeightShare), Vector2.zero);
            _shadow = HudShape.Create("Shadow", _root, style.Shadow, shadowBlur);
            _shadow.SetLook(new Vector4(shadowBlur, 0f, 0f, 0f));
            RuntimeUi.Stretch(_shadow.rectTransform);
            _picture = HudShape.Create("Picture", _root, style.Picture, 0f);
            RuntimeUi.Stretch(_picture.rectTransform);
        }

        public Transform Root => _root;

        public void SetPicture(Texture picture)
        {
            _shadow.SetPicture(picture);
            _picture.SetPicture(picture);
        }

        public void SetAlpha(float alpha)
        {
            _shadow.SetAlpha(alpha);
            _picture.SetAlpha(alpha);
        }

        public void Lift(float depth, Vector2 shadowShift)
        {
            _picture.rectTransform.localPosition = new Vector3(0f, 0f, depth);
            _shadow.rectTransform.anchoredPosition = shadowShift;
        }
    }
}

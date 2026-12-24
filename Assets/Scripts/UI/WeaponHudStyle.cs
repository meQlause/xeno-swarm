using TMPro;
using UnityEngine;

namespace ALS.UI
{
    [CreateAssetMenu(menuName = "ALS/Weapon Hud Style", fileName = "WeaponHudStyle")]
    public class WeaponHudStyle : ScriptableObject
    {
        private const string ResourcePath = "UI/WeaponHudStyle";

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        [SerializeField]
        private Material _glass;

        [SerializeField]
        private Material _gauge;

        [SerializeField]
        private Material _picture;

        [SerializeField]
        private Material _shadow;

        [SerializeField]
        private TMP_FontAsset _titleFont;

        [SerializeField]
        private Material _titleInk;

        [SerializeField]
        private TMP_FontAsset _bodyFont;

        [SerializeField]
        private Material _bodyInk;

        public Material Glass => _glass;

        public Material Gauge => _gauge;

        public Material Picture => _picture;

        public Material Shadow => _shadow;

        public static WeaponHudStyle Load() => Resources.Load<WeaponHudStyle>(ResourcePath);

        public TMP_Text AddTitle(string name, Transform parent, float size, Rect box) =>
            Dress(RuntimeUi.Label(name, parent, string.Empty, size), _titleFont, _titleInk, box);

        public TMP_Text AddBody(string name, Transform parent, float size, Rect box) =>
            Dress(RuntimeUi.Label(name, parent, string.Empty, size), _bodyFont, _bodyInk, box);

        private static TMP_Text Dress(TMP_Text label, TMP_FontAsset font, Material ink, Rect box)
        {
            label.font = font;
            label.fontSharedMaterial = ink;
            label.color = UiPalette.Normal;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            RuntimeUi.Place(label.rectTransform, _middle, box.size, box.position);
            return label;
        }
    }
}

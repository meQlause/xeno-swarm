using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class CurrencyIcon : MonoBehaviour
    {
        private const int Resolution = 96;
        private const float Side = 40f;
        private const float LightStrength = 0.6f;

        private static readonly Color _scrapColor = new Color32(255, 196, 64, 255);
        private static readonly Color _emberColor = new Color32(255, 112, 52, 255);

        private Sprite _sprite;

        public static void AddScrap(TMP_Text label) => Add(label, _scrapColor, Nut);

        public static void AddEmber(TMP_Text label) => Add(label, _emberColor, Flame);

        private static void Add(TMP_Text label, Color color, System.Func<Vector2, float> inside)
        {
            var image = RuntimeUi.Panel("Icon", label.transform, Color.white);
            RuntimeUi.Place(image.rectTransform, new Vector2(0f, 0.5f), new Vector2(Side, Side), Vector2.zero);
            var icon = image.gameObject.AddComponent<CurrencyIcon>();
            icon._sprite = SpritePainter.PaintUnit(Resolution, spot => Shade(spot, color, inside));
            image.sprite = icon._sprite;
            label.margin = new Vector4(Side, 0f, 0f, 0f);
        }

        private static Color Shade(Vector2 spot, Color color, System.Func<Vector2, float> inside)
        {
            var face = Relief.Lit(color, spot, LightStrength);
            var core = Mathf.Clamp01(inside(spot) * 5f);
            var lit = Color.Lerp(face * new Color(0.62f, 0.62f, 0.62f, 1f), face, core);
            var shadow = new Color(0f, 0f, 0f, Cover(inside(spot + new Vector2(-0.04f, 0.12f))) * 0.6f);
            return Relief.Over(shadow, lit, Cover(inside(spot)));
        }

        private static float Cover(float inside) => Mathf.Clamp01((inside * Resolution * 0.5f) + 0.5f);

        private static float Nut(Vector2 spot)
        {
            var side = new Vector2(Mathf.Abs(spot.x), Mathf.Abs(spot.y));
            var hexagon = 0.72f - Mathf.Max(side.y, (side.x * 0.866f) + (side.y * 0.5f));
            return Mathf.Min(hexagon, spot.magnitude - 0.32f);
        }

        private static float Flame(Vector2 spot)
        {
            var body = Shapes.Disc(spot, new Vector2(0f, -0.26f), 0.52f);
            var tip = Shapes.Triangle(
                spot,
                new Vector2(-0.5f, -0.12f),
                new Vector2(0.5f, -0.12f),
                new Vector2(0.14f, 0.86f)
            );
            var hollow = Shapes.Disc(spot, new Vector2(0f, -0.4f), 0.17f);
            return Mathf.Min(Mathf.Max(body, tip), -hollow);
        }

        private void OnDestroy() => SpritePainter.Release(_sprite);
    }
}

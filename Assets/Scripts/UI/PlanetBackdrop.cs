using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class PlanetBackdrop : MonoBehaviour
    {
        private const int Width = 640;
        private const int Height = 320;
        private const float PlanetRadius = 330f;
        private const float AtmosphereWidth = 90f;
        private const float SunReach = 150f;
        private const float StarChance = 0.9975f;
        private const float DriftScale = 1.06f;
        private const float DriftSpeed = 0.05f;

        private static readonly Vector2 _planet = new Vector2(190f, -330f);
        private static readonly Vector2 _towardSun = new Vector2(-0.34f, 0.94f);
        private static readonly Color _space = new Color32(5, 8, 16, 255);
        private static readonly Color _haze = new Color32(20, 24, 48, 255);
        private static readonly Color _air = new Color32(62, 200, 240, 255);
        private static readonly Color _sun = new Color32(255, 176, 92, 255);
        private static readonly Color _land = new Color32(16, 22, 28, 255);

        private Sprite _picture;

        public static void Create(Transform parent)
        {
            var image = RuntimeUi.Panel("Backdrop", parent, Color.white);
            image.raycastTarget = true;
            var backdrop = image.gameObject.AddComponent<PlanetBackdrop>();
            backdrop._picture = SpritePainter.Paint(new Vector2Int(Width, Height), Shade);
            image.sprite = backdrop._picture;
            RuntimeUi.Stretch(image.rectTransform);
        }

        private static Color Shade(Vector2 spot)
        {
            var away = spot - _planet;
            var height = away.magnitude - PlanetRadius;
            var facing = Mathf.Clamp01(Vector2.Dot(away.normalized, _towardSun));
            var warmth = Mathf.Pow(facing, 26f);
            if (height < 0f)
            {
                var rim = Mathf.Clamp01(1f + (height / 26f));
                return Color.Lerp(_land, Color.Lerp(_air, _sun, warmth), rim * rim * (0.25f + (0.6f * facing)));
            }

            var sky = Color.Lerp(_space, _haze, Mathf.Clamp01(1f - (height / 260f)));
            var glow = Mathf.Clamp01(1f - (height / AtmosphereWidth));
            sky = Color.Lerp(sky, _air, glow * glow * (0.12f + (0.55f * facing)));
            var sunPlace = _planet + (_towardSun * (PlanetRadius + 4f));
            var flare = Mathf.Clamp01(1f - ((spot - sunPlace).magnitude / SunReach));
            sky = Color.Lerp(sky, _sun, flare * flare * 0.9f);
            var star = Noise(spot);
            return star > StarChance ? Color.Lerp(sky, Color.white, 0.35f + (Noise(-spot) * 0.6f)) : sky;
        }

        private static float Noise(Vector2 spot) =>
            Mathf.Repeat(Mathf.Sin(Vector2.Dot(spot, new Vector2(12.9898f, 78.233f))) * 43758.547f, 1f);

        private void Update()
        {
            var wave = 0.5f - (0.5f * Mathf.Cos(Time.unscaledTime * DriftSpeed));
            transform.localScale = Vector3.one * Mathf.Lerp(1f, DriftScale, wave);
        }

        private void OnDestroy() => SpritePainter.Release(_picture);
    }
}

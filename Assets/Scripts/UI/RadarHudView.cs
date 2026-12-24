using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class RadarHudView : MonoBehaviour
    {
        private const float Diameter = 216f;
        private const float CenterX = -126f;
        private const float CenterY = -228f;
        private const float DialSize = 240f;
        private const float PlayerSize = 46f;
        private const string MapText = "MAP";
        private const string MetresFormat = "{0} m";

        private static readonly Vector2 _center = new Vector2(0.5f, 0.5f);
        private static readonly Rect _chipArea = new Rect(0f, -116f, 124f, 40f);
        private static readonly Rect _mapArea = new Rect(0f, 108f, 96f, 34f);

        private RadarSprites _sprites;
        private MapIcons _icons;
        private HudSkin _skin;
        private RadarTerrainMap _terrainMap;
        private Texture2D _terrainTexture;
        private RawImage _terrainImage;
        private RectTransform _player;
        private RectTransform _beam;
        private RectTransform _pins;
        private RadarDots _aliens;
        private RadarChip _chip;

        public static RadarHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("RadarMinimap", parent);
            root.anchorMin = Vector2.one;
            root.anchorMax = Vector2.one;
            root.pivot = _center;
            root.sizeDelta = new Vector2(Diameter, Diameter);
            root.anchoredPosition = new Vector2(CenterX, CenterY);
            root.gameObject.AddComponent<Canvas>();
            root.gameObject.AddComponent<GraphicRaycaster>();
            var view = root.gameObject.AddComponent<RadarHudView>();
            view.Build();
            return view;
        }

        public RadarPin AddPin(MapIconKind kind) => new RadarPin(_pins, _sprites, _icons, kind);

        public void AddMapOpener(Action open)
        {
            var area = RuntimeUi.Panel("Opener", transform, Color.clear);
            area.raycastTarget = true;
            RuntimeUi.Stretch(area.rectTransform);
            area.gameObject.AddComponent<Button>().onClick.AddListener(() => open());
            new RadarChip("MapHint", transform, _skin, _mapArea).Show(MapText, 0, UiPalette.Cooling);
        }

        public void SetTerrainSource(Func<Vector3, bool> isWalkable)
        {
            _terrainMap.SetSource(isWalkable);
            _terrainImage.gameObject.SetActive(_terrainMap.HasSource);
        }

        public void Render(RadarLens lens, float playerYaw, IReadOnlyList<Vector3> aliens)
        {
            _terrainMap.TryBakeTo(_terrainTexture, lens);
            _terrainImage.rectTransform.anchoredPosition =
                lens.Project(_terrainMap.BakedCenter).NormalizedOffset * RadarPin.DiscRadius;
            var turn = Quaternion.Euler(0f, 0f, RadarMath.PlayerArrowAngle(playerYaw, lens.CameraYaw));
            _player.localRotation = turn;
            _beam.localRotation = turn;
            _aliens.Render(aliens, lens);
        }

        public void ShowDistance(RadarSample sample)
        {
            if (!sample.HasTarget)
            {
                _chip.Hide();
                return;
            }

            var color = MapIcons.ColorOf(MapIconKind.Goal);
            _chip.Show(MetresFormat, RadarMath.DisplayMeters(sample.DistanceMeters), color);
        }

        public void ShowCount(string format, int number) => _chip.Show(format, number, UiPalette.Normal);

        private RectTransform Layer(string label, Sprite sprite, Color color, float size)
        {
            var image = RuntimeUi.Panel(label, transform, color);
            image.sprite = sprite;
            RuntimeUi.Place(image.rectTransform, _center, new Vector2(size, size), Vector2.zero);
            return image.rectTransform;
        }

        private void Build()
        {
            _sprites = RadarSprites.Create();
            _icons = new MapIcons();
            _skin = HudSkin.Load();
            _terrainMap = new RadarTerrainMap();
            _terrainTexture = RadarTerrainMap.CreateTexture();
            var disc = RadarPin.DiscRadius * 2f;
            var terrain = RuntimeUi.Rect("Terrain", transform);
            RuntimeUi.Place(terrain, _center, new Vector2(disc, disc), Vector2.zero);
            _terrainImage = terrain.gameObject.AddComponent<RawImage>();
            _terrainImage.texture = _terrainTexture;
            _terrainImage.raycastTarget = false;
            _terrainImage.gameObject.SetActive(false);
            _beam = Layer("Beam", _sprites.Beam, UiPalette.Cooling, disc);
            _aliens = new RadarDots(RuntimeUi.Rect("Aliens", transform), _sprites.Bead);
            Layer("Glass", _sprites.Glass, Color.white, DialSize);
            Layer("Line", _sprites.Line, Color.white, DialSize);
            _player = Layer("Player", _sprites.Arrow, UiPalette.Cooling, PlayerSize);
            _pins = RuntimeUi.Rect("Pins", transform);
            _chip = new RadarChip("Distance", transform, _skin, _chipArea);
        }

        private void OnDestroy()
        {
            _sprites?.Release();
            _icons?.Release();
            RadarSprites.DestroyAsset(_terrainTexture);
        }
    }
}

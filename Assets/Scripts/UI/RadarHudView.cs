using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class RadarHudView : MonoBehaviour
    {
        private const float Diameter = 112f;
        private const float CenterX = -102f;
        private const float CenterY = -182f;
        private const float TerrainInset = 2f;
        private const float CrosshairSpan = Diameter - 20f;
        private const float PlayerGlowSize = 26f;
        private const float PlayerSize = 20f;
        private const float DotSize = 14f;
        private const float RimArrowSize = 18f;
        private const float InnerRadius = 42f;
        private const float RimRadius = 52f;
        private const float LabelOffsetY = -72f;

        private static readonly Vector2 _center = new Vector2(0.5f, 0.5f);
        private static readonly Color _ringColor = new Color32(68, 198, 222, 220);
        private static readonly Color _crosshairColor = new Color32(110, 220, 235, 36);
        private static readonly Color _playerGlowColor = new Color32(62, 246, 255, 64);
        private static readonly Color _objectiveColor = new Color(1f, 0.78f, 0.16f, 1f);
        private static readonly Color _badgeColor = new Color32(8, 16, 22, 200);

        private RadarSprites _sprites;
        private RadarTerrainMap _terrainMap;
        private Texture2D _terrainTexture;
        private RawImage _terrainImage;
        private RectTransform _playerArrow;
        private RectTransform _playerGlow;
        private RectTransform _targetDot;
        private RectTransform _rimArrow;
        private GameObject _distanceBadge;
        private TMP_Text _distanceLabel;
        private int _lastMeters = -1;
        private bool _hasShownTarget;

        public static RadarHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("RadarMinimap", parent);
            root.anchorMin = Vector2.one;
            root.anchorMax = Vector2.one;
            root.pivot = _center;
            root.sizeDelta = new Vector2(Diameter, Diameter);
            root.anchoredPosition = new Vector2(CenterX, CenterY);
            var view = root.gameObject.AddComponent<RadarHudView>();
            view.Build();
            return view;
        }

        public RadarMarker CreateMarker(Color color) => new RadarMarker(transform, _sprites, color);

        public void SetTerrainSource(Func<Vector3, bool> isWalkable)
        {
            _terrainMap.SetSource(isWalkable);
            if (_terrainImage != null)
            {
                _terrainImage.gameObject.SetActive(_terrainMap.HasSource);
            }
        }

        public void UpdateTerrain(Vector3 playerPosition, float cameraYaw, float range)
        {
            _terrainMap.TryBakeTo(_terrainTexture, playerPosition, cameraYaw, range);
        }

        public void SetState(float playerArrowAngle, RadarSample sample)
        {
            var rotation = Quaternion.Euler(0f, 0f, playerArrowAngle);
            _playerArrow.localRotation = rotation;
            _playerGlow.localRotation = rotation;
            if (!sample.HasTarget)
            {
                HideTarget();
                return;
            }

            UpdateMarkers(sample);
            UpdateDistance(RadarMath.DisplayMeters(sample.DistanceMeters));
        }

        private static void CenterRect(RectTransform rect, Vector2 size, Vector2 position)
        {
            rect.anchorMin = _center;
            rect.anchorMax = _center;
            rect.pivot = _center;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private RectTransform MakeElement(string name, Sprite sprite, Color color, Vector2 size)
        {
            var image = RuntimeUi.Panel(name, transform, color);
            if (sprite != null)
            {
                image.sprite = sprite;
            }

            CenterRect(image.rectTransform, size, Vector2.zero);
            return image.rectTransform;
        }

        private void Build()
        {
            _sprites = RadarSprites.Create();
            _terrainMap = new RadarTerrainMap();
            _terrainTexture = RadarTerrainMap.CreateTexture();
            var backdrop = RuntimeUi.Panel("Backdrop", transform, UiPalette.GlassCard);
            backdrop.sprite = _sprites.Circle;
            RuntimeUi.Stretch(backdrop.rectTransform);
            var terrainRect = RuntimeUi.Rect("Terrain", transform);
            RuntimeUi.Stretch(terrainRect, TerrainInset, TerrainInset);
            _terrainImage = terrainRect.gameObject.AddComponent<RawImage>();
            _terrainImage.texture = _terrainTexture;
            _terrainImage.raycastTarget = false;
            _terrainImage.gameObject.SetActive(false);
            MakeElement("CrosshairH", null, _crosshairColor, new Vector2(CrosshairSpan, 1f));
            MakeElement("CrosshairV", null, _crosshairColor, new Vector2(1f, CrosshairSpan));
            var ring = RuntimeUi.Panel("Ring", transform, _ringColor);
            ring.sprite = _sprites.Ring;
            RuntimeUi.Stretch(ring.rectTransform);
            _playerGlow = MakeElement("PlayerGlow", _sprites.Circle, _playerGlowColor, Vector2.one * PlayerGlowSize);
            _playerArrow = MakeElement("PlayerArrow", _sprites.Arrow, UiPalette.Cooling, Vector2.one * PlayerSize);
            _targetDot = MakeElement("TargetDot", _sprites.Circle, _objectiveColor, Vector2.one * DotSize);
            _rimArrow = MakeElement("RimArrow", _sprites.Arrow, _objectiveColor, Vector2.one * RimArrowSize);
            BuildLabel();
            HideTarget();
        }

        private void BuildLabel()
        {
            var pos = new Vector2(0f, LabelOffsetY);
            var badge = RuntimeUi.Panel("DistanceBadge", transform, _badgeColor);
            CenterRect(badge.rectTransform, new Vector2(74f, 22f), pos);
            _distanceBadge = badge.gameObject;
            _distanceLabel = RuntimeUi.Label("Distance", transform, string.Empty, 17f);
            _distanceLabel.fontStyle = FontStyles.Bold;
            _distanceLabel.alignment = TextAlignmentOptions.Center;
            _distanceLabel.color = UiPalette.Normal;
            CenterRect(_distanceLabel.rectTransform, new Vector2(110f, 26f), pos);
        }

        private void UpdateMarkers(RadarSample sample)
        {
            _hasShownTarget = true;
            _targetDot.gameObject.SetActive(sample.IsInRange);
            _rimArrow.gameObject.SetActive(!sample.IsInRange);
            if (sample.IsInRange)
            {
                _targetDot.anchoredPosition = sample.NormalizedOffset * InnerRadius;
                return;
            }

            _rimArrow.anchoredPosition = sample.NormalizedOffset * RimRadius;
            _rimArrow.localRotation = Quaternion.Euler(0f, 0f, sample.RimAngleDegrees);
        }

        private void UpdateDistance(int meters)
        {
            _distanceBadge.SetActive(true);
            _distanceLabel.gameObject.SetActive(true);
            if (meters == _lastMeters)
            {
                return;
            }

            _lastMeters = meters;
            _distanceLabel.SetText("{0}m", meters);
        }

        private void HideTarget()
        {
            if (!_hasShownTarget && !_distanceLabel.gameObject.activeSelf)
            {
                return;
            }

            _hasShownTarget = false;
            _lastMeters = -1;
            _targetDot.gameObject.SetActive(false);
            _rimArrow.gameObject.SetActive(false);
            _distanceBadge.SetActive(false);
            _distanceLabel.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _sprites?.Dispose();
            RadarSprites.DestroyAsset(_terrainTexture);
        }
    }
}

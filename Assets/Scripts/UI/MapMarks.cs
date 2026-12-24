using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class MapMarks
    {
        private const float IconSize = 74f;
        private const float GoalSize = 92f;
        private const float PlayerSize = 84f;
        private const float BeamSize = 260f;
        private const float PulseSize = 150f;
        private const float PulseSeconds = 1.1f;
        private const string MetresFormat = "{0} m";

        private static readonly Color _dimColor = new Color(0.5f, 0.5f, 0.55f, 0.85f);
        private static readonly Rect _goalChip = new Rect(0f, -62f, 150f, 46f);

        private readonly List<RectTransform> _marks = new List<RectTransform>();
        private readonly RadarSprites _shapes = RadarSprites.Create();
        private readonly HudSkin _skin = HudSkin.Load();
        private readonly Transform _board;

        public MapMarks(Transform board)
        {
            _board = board;
        }

        public MapIcons Icons { get; } = new MapIcons();

        public void Clear()
        {
            foreach (var mark in _marks)
            {
                mark.DOKill();
                Object.Destroy(mark.gameObject);
            }

            _marks.Clear();
        }

        public void Place(MapIconKind kind, Vector2 spot, bool isBright) =>
            Add(kind.ToString(), Icons.SpriteOf(kind), spot, IconSize).color = isBright ? Color.white : _dimColor;

        public void PlaceGoal(MapIconKind kind, Vector2 spot, int meters)
        {
            Pulse(spot, MapIcons.ColorOf(kind));
            var icon = Add(kind.ToString(), Icons.SpriteOf(kind), spot, GoalSize);
            new RadarChip("Distance", icon.transform, _skin, _goalChip).Show(
                MetresFormat,
                meters,
                MapIcons.ColorOf(MapIconKind.Goal)
            );
        }

        public void PlacePlayer(Vector2 spot, float angle)
        {
            var turn = Quaternion.Euler(0f, 0f, angle);
            Pulse(spot, UiPalette.Cooling);
            var beam = Add("Beam", _shapes.Beam, spot, BeamSize);
            beam.color = UiPalette.Cooling;
            beam.rectTransform.localRotation = turn;
            var arrow = Add("Player", _shapes.Arrow, spot, PlayerSize);
            arrow.color = UiPalette.Cooling;
            arrow.rectTransform.localRotation = turn;
        }

        public void Release()
        {
            Clear();
            Icons.Release();
            _shapes.Release();
        }

        private void Pulse(Vector2 spot, Color color)
        {
            var ring = Add("Pulse", _shapes.Pulse, spot, PulseSize);
            ring.color = color;
            var rect = ring.rectTransform;
            rect.localScale = Vector3.zero;
            rect.DOScale(1f, PulseSeconds).SetEase(Ease.OutCubic).SetLoops(-1).SetUpdate(true);
        }

        private Image Add(string label, Sprite sprite, Vector2 spot, float size)
        {
            var image = RuntimeUi.Panel(label, _board, Color.white);
            image.sprite = sprite;
            var rect = image.rectTransform;
            rect.anchorMin = spot;
            rect.anchorMax = spot;
            rect.sizeDelta = new Vector2(size, size);
            _marks.Add(rect);
            return image;
        }
    }
}

using System;
using System.Collections.Generic;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class MapView : MonoBehaviour
    {
        private const int SortingOrder = 950;
        private const float Side = 940f;
        private const float TitleSize = 52f;
        private const float LegendSize = 32f;
        private const float PlayerSize = 46f;
        private const float Zoom = 3.5f;
        private const string Title = "PETA";
        private const string CloseText = "TUTUP";
        private const string Legend =
            "<color=#3EF6FF>▲</color> Kamu\n\n<color=#FFC729>■</color> Tujuan\n\n"
            + "<color=#FFFFFF>■</color> Checkpoint"
            + "\n\n<color=#5CFF7A>■</color> Keluar\n\n<size=75%>ketuk peta: zoom</size>";

        private readonly List<GameObject> _marks = new List<GameObject>();
        private RectTransform _board;
        private RawImage _picture;
        private RadarSprites _sprites;
        private MapFrame _frame;
        private Vector2 _playerSpot;
        private bool _isZoomed;
        private TMP_Text _heading;

        public event Action Closed;

        public static MapView Create()
        {
            var root = OverlayParts.Canvas("StoryMap", SortingOrder);
            var view = root.AddComponent<MapView>();
            view.Build(root.transform);
            root.SetActive(false);
            return view;
        }

        public static void AddOpener(RectTransform target, Action open)
        {
            var area = OverlayParts.Box(target, "Opener", Vector2.zero, Vector2.one);
            OverlayParts.Fill(area, Color.clear);
            area.gameObject.AddComponent<Button>().onClick.AddListener(() => open());
        }

        public void SetGoal(string goal) => _heading.text = Title + "\n<size=50%>" + goal;

        public void Open(MapGrid grid, float cameraYaw)
        {
            if (_picture.texture == null)
            {
                _frame = MapFrame.Fit(grid.Bounds(), cameraYaw);
                _picture.texture = MapPainter.Paint(grid, _frame);
            }

            _marks.ForEach(Destroy);
            _marks.Clear();
            _isZoomed = false;
            _board.localScale = Vector3.one;
            _board.anchoredPosition = Vector2.zero;
            gameObject.SetActive(true);
        }

        public void Mark(Vector3 world, Color color, float size)
        {
            Place(world, size).color = color;
        }

        public void MarkPlayer(Vector3 world, float angle)
        {
            _playerSpot = _frame.ToMap(new Vector2(world.x, world.z));
            var arrow = Place(world, PlayerSize);
            arrow.sprite = _sprites.Arrow;
            arrow.color = Color.cyan;
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void ToggleZoom()
        {
            _isZoomed = !_isZoomed;
            var scale = _isZoomed ? Zoom : 1f;
            _board.localScale = Vector3.one * scale;
            _board.anchoredPosition = _isZoomed ? ((Vector2.one * 0.5f) - _playerSpot) * (Side * scale) : Vector2.zero;
            foreach (var mark in _marks)
            {
                mark.transform.localScale = Vector3.one / scale;
            }
        }

        private Image Place(Vector3 world, float size)
        {
            var spot = _frame.ToMap(new Vector2(world.x, world.z));
            var box = OverlayParts.Box(_board, "Mark", spot, spot);
            box.sizeDelta = new Vector2(size, size);
            _marks.Add(box.gameObject);
            return OverlayParts.Fill(box, Color.white);
        }

        private void Build(Transform root)
        {
            _sprites = RadarSprites.Create();
            var shade = OverlayParts.Box(root, "Shade", Vector2.zero, Vector2.one);
            OverlayParts.Fill(shade, new Color(0f, 0f, 0f, 0.85f));
            BuildBoard(root);
            var heading = OverlayParts.Box(root, "Title", new Vector2(0.01f, 0.7f), new Vector2(0.19f, 0.96f));
            _heading = OverlayParts.Label(heading, TitleSize);
            var legend = OverlayParts.Box(root, "Legend", new Vector2(0.02f, 0.3f), new Vector2(0.2f, 0.66f));
            OverlayParts.Label(legend, LegendSize).text = Legend;
            var close = OverlayParts.Box(root, "Close", new Vector2(0.84f, 0.86f), new Vector2(0.97f, 0.96f));
            OverlayParts.Fill(close, new Color(0.1f, 0.3f, 0.36f, 1f));
            close.gameObject.AddComponent<Button>().onClick.AddListener(() => Closed?.Invoke());
            var label = OverlayParts.Box(close, "Text", Vector2.zero, Vector2.one);
            OverlayParts.Label(label, LegendSize).text = CloseText;
        }

        private void BuildBoard(Transform root)
        {
            var middle = Vector2.one * 0.5f;
            var window = OverlayParts.Box(root, "Window", middle, middle);
            window.sizeDelta = new Vector2(Side, Side);
            window.gameObject.AddComponent<RectMask2D>();
            _board = OverlayParts.Box(window, "Board", Vector2.zero, Vector2.one);
            _picture = _board.gameObject.AddComponent<RawImage>();
            _board.gameObject.AddComponent<Button>().onClick.AddListener(ToggleZoom);
        }
    }
}

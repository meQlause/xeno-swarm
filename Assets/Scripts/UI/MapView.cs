using System;
using System.Collections.Generic;
using ALS.Core;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class MapView : MonoBehaviour
    {
        private const int SortingOrder = 950;
        private const float Zoom = 3f;
        private const float BoardSide = 972f;
        private const float ColumnWidth = 520f;
        private const float Margin = 36f;
        private const float FramePadding = 18f;
        private const float CloseSize = 112f;
        private const float OpenSeconds = 0.22f;
        private const float ClosedScale = 0.86f;

        private static readonly Color _shadeColor = new Color(0.01f, 0.02f, 0.03f, 0.74f);
        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        private RectTransform _content;
        private RectTransform _board;
        private ScrollRect _scroll;
        private RawImage _picture;
        private CanvasGroup _group;
        private MapFrame _frame;
        private MapMarks _marks;
        private MapLegend _legend;
        private Vector2 _playerSpot;
        private bool _isZoomed;

        public event Action Closed;

        public static MapView Create()
        {
            var root = OverlayParts.Canvas("StoryMap", SortingOrder);
            var view = root.AddComponent<MapView>();
            view.Build(root.transform);
            root.SetActive(false);
            return view;
        }

        public void Open(MapGrid grid, float cameraYaw, string goal)
        {
            if (_picture.texture == null)
            {
                _frame = MapFrame.Fit(grid.Bounds(), cameraYaw);
                _picture.texture = MapPainter.Paint(grid, _frame);
            }

            _marks.Clear();
            _legend.SetGoal(goal);
            gameObject.SetActive(true);
            SetZoom(false);
            _content.localScale = Vector3.one * ClosedScale;
            _content.DOScale(1f, OpenSeconds).SetEase(Ease.OutBack).SetUpdate(true);
            _group.alpha = 0f;
            _group.DOFade(1f, OpenSeconds).SetUpdate(true);
        }

        public void Hide()
        {
            _content.DOKill();
            _group.DOKill();
            gameObject.SetActive(false);
        }

        public void Mark(MapIconKind kind, Vector3 world, bool isBright) =>
            _marks.Place(kind, SpotOf(world), isBright);

        public void MarkGoal(MapIconKind kind, Vector3 world, int meters) =>
            _marks.PlaceGoal(kind, SpotOf(world), meters);

        public void MarkPlayer(Vector3 world, float angle)
        {
            _playerSpot = SpotOf(world);
            _marks.PlacePlayer(_playerSpot, angle);
        }

        private Vector2 SpotOf(Vector3 world) => _frame.ToMap(new Vector2(world.x, world.z));

        private void SetZoom(bool isZoomed)
        {
            _isZoomed = isZoomed;
            _scroll.enabled = isZoomed;
            var side = isZoomed ? BoardSide * Zoom : BoardSide;
            _board.sizeDelta = new Vector2(side, side);
            _board.anchoredPosition = isZoomed ? (_middle - _playerSpot) * side : Vector2.zero;
        }

        private void Build(Transform root)
        {
            var shade = OverlayParts.Box(root, "Shade", Vector2.zero, Vector2.one);
            OverlayParts.Fill(shade, _shadeColor);
            var skin = HudSkin.Load();
            _content = RuntimeUi.Rect("Content", root);
            RuntimeUi.Stretch(_content);
            _content.gameObject.AddComponent<SafeArea>();
            _group = _content.gameObject.AddComponent<CanvasGroup>();
            var panel = SkinParts.Frame("Frame", _content, skin.Panel);
            RuntimeUi.Stretch(panel, Margin, Margin);
            panel.offsetMin = new Vector2(ColumnWidth, Margin);
            BuildBoard(panel);
            _legend = new MapLegend(_content, skin, _marks.Icons, ColumnWidth);
            BuildClose(panel);
            BackKey.Attach(gameObject, () => true, () => Closed?.Invoke());
        }

        private void BuildBoard(Transform panel)
        {
            var window = RuntimeUi.Rect("Window", panel);
            RuntimeUi.Stretch(window, FramePadding, FramePadding);
            window.gameObject.AddComponent<RectMask2D>();
            _board = RuntimeUi.Rect("Board", window);
            RuntimeUi.Place(_board, _middle, Vector2.zero, Vector2.zero);
            _picture = _board.gameObject.AddComponent<RawImage>();
            _board.gameObject.AddComponent<Button>().onClick.AddListener(() => SetZoom(!_isZoomed));
            _scroll = window.gameObject.AddComponent<ScrollRect>();
            _scroll.content = _board;
            _scroll.viewport = window;
            _marks = new MapMarks(_board);
        }

        private void BuildClose(Transform panel)
        {
            var area = RuntimeUi.Panel("Close", panel, Color.clear);
            area.raycastTarget = true;
            var size = new Vector2(CloseSize, CloseSize);
            RuntimeUi.Place(area.rectTransform, Vector2.one, size, new Vector2(-34f, -34f));
            area.gameObject.AddComponent<Button>().onClick.AddListener(() => Closed?.Invoke());
            ActionButton.Create(area.rectTransform, new ButtonLook(ButtonGlyph.Close, UiPalette.Crit));
        }

        private void OnDestroy()
        {
            _marks.Release();
            RadarSprites.DestroyAsset(_picture.texture);
        }
    }
}

using System;
using ALS.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class SkillGraphView : MonoBehaviour
    {
        [SerializeField]
        private ScrollRect _scroll;

        [SerializeField]
        private RectTransform _content;

        [SerializeField]
        private SkillNodeButton _nodePrefab;

        [SerializeField]
        private Image _linkPrefab;

        [SerializeField]
        private float _spacing = 190f;

        [SerializeField]
        private float _linkThickness = 8f;

        [SerializeField]
        private float _margin = 140f;

        private SkillNodeData[] _nodes;
        private SkillNodeButton[] _buttons;
        private int _selected = -1;

        public event Action<int> Selected;

        public int SelectedIndex => _selected;

        public void Build(SkillNodeData[] nodes, SkillLinkData[] links)
        {
            _nodes = nodes;
            _buttons = new SkillNodeButton[nodes.Length];
            var bounds = new Rect(nodes[0].Position, Vector2.zero);
            foreach (var node in nodes)
            {
                bounds.min = Vector2.Min(bounds.min, node.Position);
                bounds.max = Vector2.Max(bounds.max, node.Position);
            }

            _content.sizeDelta = (bounds.size * _spacing) + (Vector2.one * _margin * 2f);
            BuildLinks(links, bounds.min);
            BuildNodes(bounds.min);
        }

        public void ShowStart()
        {
            if (_selected < 0)
            {
                Select(Mathf.Max(0, Array.FindIndex(_nodes, node => node.State == SkillState.Available)));
            }

            Canvas.ForceUpdateCanvases();
            var view = _scroll.viewport.rect.size;
            var spot = ((RectTransform)_buttons[_selected].transform).anchoredPosition - (view * 0.5f);
            var room = _content.rect.size - view;
            _scroll.normalizedPosition = new Vector2(Share(spot.x, room.x), Share(spot.y, room.y));
        }

        public void Refresh(int ember)
        {
            for (var index = 0; index < _nodes.Length; index++)
            {
                var data = _nodes[index];
                _buttons[index].Refresh(data, index == _selected, data.Cost <= ember);
            }
        }

        public void Select(int index)
        {
            _selected = index;
            Selected?.Invoke(index);
        }

        private static float Share(float spot, float room) => room <= 0f ? 0.5f : Mathf.Clamp01(spot / room);

        private Vector2 ToLocal(Vector2 position, Vector2 origin)
        {
            return ((position - origin) * _spacing) + (Vector2.one * _margin);
        }

        private void BuildNodes(Vector2 origin)
        {
            for (var index = 0; index < _nodes.Length; index++)
            {
                var button = Instantiate(_nodePrefab, _content);
                ((RectTransform)button.transform).anchoredPosition = ToLocal(_nodes[index].Position, origin);
                button.Bind(index, _nodes[index].Title);
                button.Tapped += Select;
                _buttons[index] = button;
            }
        }

        private void BuildLinks(SkillLinkData[] links, Vector2 origin)
        {
            foreach (var link in links)
            {
                var from = ToLocal(_nodes[link.FirstIndex].Position, origin);
                var end = ToLocal(_nodes[link.SecondIndex].Position, origin);
                var line = (RectTransform)Instantiate(_linkPrefab, _content).transform;
                var offset = end - from;
                line.anchoredPosition = from + (offset * 0.5f);
                line.sizeDelta = new Vector2(offset.magnitude, _linkThickness);
                line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg);
            }
        }
    }
}

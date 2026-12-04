using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class SkillNodeButton : MonoBehaviour
    {
        [SerializeField]
        private Button _button;

        [SerializeField]
        private Image _frame;

        [SerializeField]
        private Image _selection;

        [SerializeField]
        private TMP_Text _title;

        [SerializeField]
        private TMP_Text _cost;

        private int _index;

        public event Action<int> Tapped;

        public void Bind(int index, string title)
        {
            _index = index;
            _title.text = title;
            _button.onClick.AddListener(() => Tapped?.Invoke(_index));
        }

        public void Refresh(SkillNodeData data, bool isSelected, bool isAffordable)
        {
            _selection.enabled = isSelected;
            _frame.color = UiPalette.ForNode(data.Branch, data.State);
            _cost.text = data.State == SkillState.Owned ? string.Empty : data.Cost.ToString();
            _cost.color = isAffordable ? UiPalette.Normal : UiPalette.Overheat;
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ActiveSkillPicker : MonoBehaviour
    {
        [SerializeField]
        private Button[] _options;

        [SerializeField]
        private Color _selectedColor = Color.white;

        [SerializeField]
        private Color _idleColor = new Color(0.45f, 0.5f, 0.52f, 1f);

        public event Action<int> Picked;

        public void Show(bool isVisible, int selected)
        {
            gameObject.SetActive(isVisible);
            for (var index = 0; index < _options.Length; index++)
            {
                _options[index].image.color = index == selected ? _selectedColor : _idleColor;
            }
        }

        private void Awake()
        {
            for (var index = 0; index < _options.Length; index++)
            {
                var picked = index;
                _options[index].onClick.AddListener(() => Picked?.Invoke(picked));
            }
        }
    }
}

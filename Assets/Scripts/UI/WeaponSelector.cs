using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class WeaponSelector : MonoBehaviour
    {
        [SerializeField]
        private Button[] _options;

        [SerializeField]
        private TMP_Text[] _labels;

        [SerializeField]
        private Color _selectedColor = Color.white;

        [SerializeField]
        private Color _idleColor = new Color(0.45f, 0.5f, 0.52f, 1f);

        public event Action<int> Picked;

        public void Show(WeaponTabData[] tabs, int selected)
        {
            for (var index = 0; index < _options.Length; index++)
            {
                var isUsed = index < tabs.Length;
                _options[index].gameObject.SetActive(isUsed);
                if (isUsed)
                {
                    _labels[index].text = tabs[index].Title;
                    _options[index].image.color = index == selected ? _selectedColor : _idleColor;
                }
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

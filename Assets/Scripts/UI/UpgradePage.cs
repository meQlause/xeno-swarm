using System;
using UnityEngine;

namespace ALS.UI
{
    public class UpgradePage : MonoBehaviour
    {
        [SerializeField]
        private UpgradeRow[] _rows;

        [SerializeField]
        private WeaponSelector _selector;

        [SerializeField]
        private WeaponPanel _panel;

        public event Action<string> BuyPressed;

        public event Action<int> WeaponPicked;

        public event Action WeaponActionPressed;

        public void Refresh(WeaponPageData page, int scrap)
        {
            _selector.Show(page.Tabs, page.Selected);
            _panel.Show(page.Panel);
            for (var index = 0; index < _rows.Length; index++)
            {
                _rows[index].gameObject.SetActive(index < page.Rows.Length);
                if (index < page.Rows.Length)
                {
                    _rows[index].Refresh(page.Rows[index], scrap);
                }
            }
        }

        private void Awake()
        {
            foreach (var row in _rows)
            {
                row.BuyPressed += trackId => BuyPressed?.Invoke(trackId);
            }

            _selector.Picked += index => WeaponPicked?.Invoke(index);
            _panel.ActionPressed += () => WeaponActionPressed?.Invoke();
        }
    }
}

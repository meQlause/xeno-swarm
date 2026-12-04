using System;
using UnityEngine;

namespace ALS.UI
{
    public class UpgradePage : MonoBehaviour
    {
        [SerializeField]
        private UpgradeRow[] _rows;

        public event Action<string> BuyPressed;

        public void Refresh(UpgradeRowData[] data, int scrap)
        {
            for (var index = 0; index < _rows.Length; index++)
            {
                _rows[index].gameObject.SetActive(index < data.Length);
                if (index < data.Length)
                {
                    _rows[index].Refresh(data[index], scrap);
                }
            }
        }

        private void Awake()
        {
            foreach (var row in _rows)
            {
                row.BuyPressed += trackId => BuyPressed?.Invoke(trackId);
            }
        }
    }
}

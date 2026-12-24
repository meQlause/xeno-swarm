using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class UpgradeRow : MonoBehaviour
    {
        private const string PriceSuffix = " SCRAP";

        [SerializeField]
        private TMP_Text _title;

        [SerializeField]
        private TMP_Text _tier;

        [SerializeField]
        private TMP_Text _price;

        [SerializeField]
        private Button _buy;

        [SerializeField]
        private string _maxedText = "MAX";

        private string _trackId;

        public event Action<string> BuyPressed;

        public void Refresh(UpgradeRowData data, int scrap)
        {
            _trackId = data.TrackId;
            _title.text = data.Title;
            _tier.text = data.Tier + "/" + data.TierCount;
            var isMaxed = data.Tier >= data.TierCount;
            _price.text = isMaxed ? _maxedText : data.NextCost + PriceSuffix;
            _buy.interactable = !isMaxed && scrap >= data.NextCost;
        }

        private void Awake()
        {
            _buy.onClick.AddListener(() => BuyPressed?.Invoke(_trackId));
        }
    }
}

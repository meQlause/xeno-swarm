using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Weapon Upgrade Track", fileName = "UpgradeTrack")]
    public class WeaponUpgradeTrack : ScriptableObject
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _title;

        [SerializeField]
        private string _weaponId = WeaponIds.Pistol;

        [SerializeField]
        private UpgradeEffect _effect;

        [SerializeField]
        private int[] _scrapCosts = { 30, 60, 100 };

        [SerializeField]
        private float[] _amounts = { 0.1f, 0.1f, 0.1f };

        public string TrackId => _id;

        public string Title => _title;

        public string WeaponId => _weaponId;

        public UpgradeEffect Effect => _effect;

        public int TierCount => _scrapCosts.Length;

        public float AmountAt(int tier)
        {
            return _amounts[tier];
        }

        public UpgradeTrackDef ToDef()
        {
            return new UpgradeTrackDef(_id, _scrapCosts);
        }
    }
}

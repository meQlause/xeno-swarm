using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Game Data", fileName = "GameData")]
    public class GameData : ScriptableObject
    {
        [SerializeField]
        private string _bestWaveKey = "BestWave";

        [SerializeField]
        private string _waveBannerFormat = "WAVE {0}";

        [SerializeField]
        private float _deathDelaySeconds = 1.5f;

        [SerializeField]
        private int _weaponSlotCount = 4;

        public string BestWaveKey => _bestWaveKey;

        public string WaveBannerFormat => _waveBannerFormat;

        public float DeathDelaySeconds => _deathDelaySeconds;

        public int WeaponSlotCount => _weaponSlotCount;
    }
}

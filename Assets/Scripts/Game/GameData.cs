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
        private float _storyDeathSeconds = 0.5f;

        [SerializeField]
        [Range(0.05f, 1f)]
        private float _storyDeathTimeScale = 0.35f;

        [SerializeField]
        private string _checkpointBanner = "CHECKPOINT";

        [SerializeField]
        private int _weaponSlotCount = 4;

        [SerializeField]
        private string _teamPickNote = "TEAMMATE IS CHOOSING A CARD";

        public string BestWaveKey => _bestWaveKey;

        public string WaveBannerFormat => _waveBannerFormat;

        public float DeathDelaySeconds => _deathDelaySeconds;

        public float StoryDeathSeconds => _storyDeathSeconds;

        public float StoryDeathTimeScale => _storyDeathTimeScale;

        public string CheckpointBanner => _checkpointBanner;

        public string TeamPickNote => _teamPickNote;

        public int WeaponSlotCount => _weaponSlotCount;
    }
}

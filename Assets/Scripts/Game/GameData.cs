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
        private string _spectateNote = "SPECTATING - RESPAWN NEXT WAVE";

        [SerializeField]
        private string _teammateLabelFormat = "P{0}";

        [SerializeField]
        [Min(0f)]
        private float _respawnGraceSeconds = 2f;

        [SerializeField]
        [Min(0f)]
        private float _sessionResetDelaySeconds = 10f;

        [SerializeField]
        private int _weaponSlotCount = 4;

        [SerializeField]
        private string _teamPickNote = "TEAMMATE IS CHOOSING A CARD";

        [SerializeField]
        private string _podBannerFormat = "SUPPLY DROP: {0}";

        public string PodBannerFormat => _podBannerFormat;

        public string BestWaveKey => _bestWaveKey;

        public string WaveBannerFormat => _waveBannerFormat;

        public float DeathDelaySeconds => _deathDelaySeconds;

        public float StoryDeathSeconds => _storyDeathSeconds;

        public float StoryDeathTimeScale => _storyDeathTimeScale;

        public string CheckpointBanner => _checkpointBanner;

        public string TeamPickNote => _teamPickNote;

        public string SpectateNote => _spectateNote;

        public string TeammateLabelFormat => _teammateLabelFormat;

        public float RespawnGraceSeconds => _respawnGraceSeconds;

        public float SessionResetDelaySeconds => _sessionResetDelaySeconds;

        public int WeaponSlotCount => _weaponSlotCount;
    }
}

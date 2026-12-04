using UnityEngine;

namespace ALS.Weapons
{
    [CreateAssetMenu(menuName = "ALS/Heat Fx Data", fileName = "HeatFxData")]
    public class HeatFxData : ScriptableObject
    {
        [SerializeField]
        private Color _hotColor = new Color(1f, 0.28f, 0.05f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        private Color _hotEmission = new Color(5f, 0.9f, 0.1f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        private Color _flashEmission = new Color(9f, 0.3f, 0.2f, 1f);

        [SerializeField]
        private float _flashSeconds = 0.3f;

        [SerializeField]
        private int _burstCount = 24;

        [SerializeField]
        private int _readyPoolSize = 4;

        public Color HotColor => _hotColor;

        public Color HotEmission => _hotEmission;

        public Color FlashEmission => _flashEmission;

        public float FlashSeconds => _flashSeconds;

        public int BurstCount => _burstCount;

        public int ReadyPoolSize => _readyPoolSize;
    }
}

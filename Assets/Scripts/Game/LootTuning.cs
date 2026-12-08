using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Loot Tuning", fileName = "LootTuning")]
    public class LootTuning : ScriptableObject
    {
        [SerializeField]
        private float _overdriveFireRate = 0.3f;

        [SerializeField]
        private float _overdriveSeconds = 15f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _shieldFraction = 0.25f;

        [SerializeField]
        private float _shieldSeconds = 20f;

        [SerializeField]
        private int _piercingBonus = 2;

        [SerializeField]
        private float _piercingSeconds = 12f;

        [SerializeField]
        private int _grenadeMax = 6;

        [SerializeField]
        private float _grenadeRange = 7f;

        [SerializeField]
        private float _grenadeFuseSeconds = 0.6f;

        [SerializeField]
        private int _grenadesInFlight = 3;

        [SerializeField]
        private int _repeatLoreScrap = 10;

        public float OverdriveFireRate => _overdriveFireRate;

        public float ShieldFraction => _shieldFraction;

        public int PiercingBonus => _piercingBonus;

        public int GrenadeMax => _grenadeMax;

        public float GrenadeRange => _grenadeRange;

        public float GrenadeFuseSeconds => _grenadeFuseSeconds;

        public int GrenadesInFlight => _grenadesInFlight;

        public int RepeatLoreScrap => _repeatLoreScrap;

        public float Seconds(BuffKind kind)
        {
            switch (kind)
            {
                case BuffKind.Overdrive:
                    return _overdriveSeconds;
                case BuffKind.Shield:
                    return _shieldSeconds;
                default:
                    return _piercingSeconds;
            }
        }
    }
}

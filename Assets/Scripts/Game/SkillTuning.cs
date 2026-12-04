using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Skill Tuning", fileName = "SkillTuning")]
    public class SkillTuning : ScriptableObject
    {
        [SerializeField]
        private float _movingSpeed = 0.5f;

        [SerializeField]
        private float _braceSeconds = 1f;

        [SerializeField]
        private float _braceDamageBonus = 0.25f;

        [SerializeField]
        private float _siegeDamageMultiplier = 2f;

        [SerializeField]
        private float _unstoppableMoveScale = 0.35f;

        [SerializeField]
        private float _runGunFireRate = 0.25f;

        [SerializeField]
        private float _runGunHeatReduction = 0.3f;

        [SerializeField]
        private int _dancerShots = 3;

        [SerializeField]
        private float _dancerDamageMultiplier = 2f;

        [SerializeField]
        private float _perfectWindowSeconds = 0.25f;

        [SerializeField]
        private float _perfectSlowScale = 0.3f;

        [SerializeField]
        private float _perfectSlowSeconds = 1f;

        [SerializeField]
        private float _rescueHealthFraction = 0.5f;

        [SerializeField]
        private float _rescueGraceSeconds = 2f;

        [SerializeField]
        private float _warningCooldownSeconds = 6f;

        [SerializeField]
        private string _warningText = "AMBUSH";

        [SerializeField]
        private Color _plantColor = new Color(1f, 0.62f, 0.2f, 1f);

        [SerializeField]
        private float _plantPulseSize = 3.2f;

        [SerializeField]
        private float _plantGlowSize = 1.5f;

        [SerializeField]
        private float _plantPulseSeconds = 0.25f;

        [SerializeField]
        private int _effectPoolSize = 4;

        public float MovingSpeed => _movingSpeed;

        public float BraceSeconds => _braceSeconds;

        public float BraceDamageBonus => _braceDamageBonus;

        public float SiegeDamageMultiplier => _siegeDamageMultiplier;

        public float UnstoppableMoveScale => _unstoppableMoveScale;

        public float RunGunFireRate => _runGunFireRate;

        public float RunGunHeatReduction => _runGunHeatReduction;

        public int DancerShots => _dancerShots;

        public float DancerDamageMultiplier => _dancerDamageMultiplier;

        public float PerfectWindowSeconds => _perfectWindowSeconds;

        public float PerfectSlowScale => _perfectSlowScale;

        public float PerfectSlowSeconds => _perfectSlowSeconds;

        public float RescueHealthFraction => _rescueHealthFraction;

        public float RescueGraceSeconds => _rescueGraceSeconds;

        public float WarningCooldownSeconds => _warningCooldownSeconds;

        public string WarningText => _warningText;

        public Color PlantColor => _plantColor;

        public float PlantPulseSize => _plantPulseSize;

        public float PlantGlowSize => _plantGlowSize;

        public float PlantPulseSeconds => _plantPulseSeconds;

        public int EffectPoolSize => _effectPoolSize;
    }
}

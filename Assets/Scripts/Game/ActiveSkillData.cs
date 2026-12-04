using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Active Skill Data", fileName = "ActiveSkillData")]
    public class ActiveSkillData : ScriptableObject
    {
        [SerializeField]
        private LayerMask _enemyMask;

        [SerializeField]
        private int _scanCapacity = 48;

        [SerializeField]
        private float _shakeStrength = 0.6f;

        [SerializeField]
        private float _shockwaveRadius = 6f;

        [SerializeField]
        private float _shockwavePush = 3f;

        [SerializeField]
        private float _shockwaveStunSeconds = 1f;

        [SerializeField]
        private float _shockwaveCooldown = 12f;

        [SerializeField]
        private float _echoSeconds = 3f;

        [SerializeField]
        private float _echoPulseSeconds = 0.5f;

        [SerializeField]
        private float _echoLureRadius = 12f;

        [SerializeField]
        private float _echoBlastRadius = 4f;

        [SerializeField]
        private int _echoDamage = 40;

        [SerializeField]
        private float _echoCooldown = 14f;

        [SerializeField]
        private float _hologramFadeSeconds = 0.3f;

        [SerializeField]
        private float _hologramRingSize = 2.6f;

        [SerializeField]
        private float _hologramSweepSeconds = 0.35f;

        [SerializeField]
        private float _blitzRadius = 2.5f;

        [SerializeField]
        private int _blitzDamage = 25;

        [SerializeField]
        private float _blitzPush = 1.5f;

        [SerializeField]
        private float _rampageCutSeconds = 1f;

        public LayerMask EnemyMask => _enemyMask;

        public int ScanCapacity => _scanCapacity;

        public float ShakeStrength => _shakeStrength;

        public float ShockwaveRadius => _shockwaveRadius;

        public float ShockwavePush => _shockwavePush;

        public float ShockwaveStunSeconds => _shockwaveStunSeconds;

        public float ShockwaveCooldown => _shockwaveCooldown;

        public float EchoSeconds => _echoSeconds;

        public float EchoPulseSeconds => _echoPulseSeconds;

        public float EchoLureRadius => _echoLureRadius;

        public float EchoBlastRadius => _echoBlastRadius;

        public int EchoDamage => _echoDamage;

        public float EchoCooldown => _echoCooldown;

        public float BlitzRadius => _blitzRadius;

        public int BlitzDamage => _blitzDamage;

        public float BlitzPush => _blitzPush;

        public float RampageCutSeconds => _rampageCutSeconds;

        public HologramSpec ToHologramSpec()
        {
            return new HologramSpec(_echoSeconds, _hologramFadeSeconds, _hologramRingSize, _hologramSweepSeconds);
        }
    }
}

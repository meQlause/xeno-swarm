using System;
using UnityEngine;

namespace ALS.Enemies
{
    public class BossData : ScriptableObject
    {
        [SerializeField]
        private string _displayName = "BROOD TITAN";

        [SerializeField]
        private float _speed = 2f;

        [SerializeField]
        private float _turnSpeed = 120f;

        [SerializeField]
        private float _stopDistance = 3f;

        [SerializeField]
        private float _roarSeconds = 1.5f;

        [SerializeField]
        private float _attackInterval = 3f;

        [SerializeField]
        private float _spawnSeconds = 0.8f;

        [SerializeField]
        private int _summonCount = 8;

        [SerializeField]
        private float _summonRadius = 4f;

        [SerializeField]
        private float _hitFlashSeconds = 0.06f;

        [SerializeField]
        private Color _flashColor = Color.white;

        [SerializeField]
        private float _corpseSeconds = 4f;

        [SerializeField]
        private int _orbCount = 20;

        [SerializeField]
        private int _effectPoolSize = 2;

        [SerializeField]
        private BossFeelData _feel;

        [SerializeField]
        private BossStompData _stomp;

        [SerializeField]
        private BossSpitData _spit;

        [SerializeField]
        private StrikeLook[] _looks = Array.Empty<StrikeLook>();

        [SerializeField]
        private BossPatternData _pattern = new BossPatternData();

        public string DisplayName => _displayName;

        public float Speed => _speed;

        public float TurnSpeed => _turnSpeed;

        public float StopDistance => _stopDistance;

        public int SummonCount => _summonCount;

        public float SummonRadius => _summonRadius;

        public float HitFlashSeconds => _hitFlashSeconds;

        public Color FlashColor => _flashColor;

        public float CorpseSeconds => _corpseSeconds;

        public int OrbCount => _orbCount;

        public int EffectPoolSize => _effectPoolSize;

        public BossFeelData Feel => _feel;

        public BossStompData Stomp => _stomp;

        public BossSpitData Spit => _spit;

        public BossPatternData Pattern => _pattern;

        public bool HasPattern => _pattern.Moves.Length > 0;

        public StrikeLook LookAt(int index)
        {
            if (HasPattern)
            {
                return index >= 0 && index < _pattern.Moves.Length ? _pattern.Moves[index].Look : null;
            }

            return index >= 0 && index < _looks.Length ? _looks[index] : null;
        }

        public BossSettings ToSettings()
        {
            var stomp = new StompSettings(
                _stomp.Range,
                _stomp.TelegraphSeconds,
                _stomp.RecoverySeconds,
                _stomp.CooldownSeconds
            );
            return new BossSettings(
                _roarSeconds,
                stomp,
                new RangedSettings(_attackInterval, _spit.Seconds, _spawnSeconds)
            );
        }
    }
}

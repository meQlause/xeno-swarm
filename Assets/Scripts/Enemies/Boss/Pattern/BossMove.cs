using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class BossMove
    {
        [SerializeField]
        private BossAttack _windUp;

        [SerializeField]
        private BossAttack _strike;

        [SerializeField]
        private BossShape _shape;

        [SerializeField]
        private float _fromHealth = 1f;

        [SerializeField]
        private float _toHealth;

        [SerializeField]
        private float _range = 60f;

        [SerializeField]
        private float _telegraphSeconds = 1f;

        [SerializeField]
        private float _strikeSeconds = 0.3f;

        [SerializeField]
        private float _recoverySeconds = 0.6f;

        [SerializeField]
        private float _cooldownSeconds = 6f;

        [SerializeField]
        private bool _chains;

        [SerializeField]
        private bool _aimsAtTarget;

        [SerializeField]
        private float _reach = 8f;

        [SerializeField]
        private float _width = 3f;

        [SerializeField]
        private float _spread = 60f;

        [SerializeField]
        private int _count = 1;

        [SerializeField]
        private float _speed;

        [SerializeField]
        private int _damage = 20;

        [SerializeField]
        private float _exposeSeconds;

        [SerializeField]
        private bool _exposesOnlyOnMiss;

        [SerializeField]
        private bool _leavesPoison;

        [SerializeField]
        private StoryEnemyKind _summonKind;

        [SerializeField]
        private StrikeLook _look;

        public BossAttack WindUp => _windUp;

        public BossAttack Strike => _strike == BossAttack.None ? _windUp : _strike;

        public BossShape Shape => _shape;

        public BossGate Gate => new BossGate(_range, _fromHealth, _toHealth);

        public BossTiming Timing =>
            new BossTiming(
                _telegraphSeconds,
                _speed > 0f ? _reach / _speed : _strikeSeconds,
                _recoverySeconds,
                _cooldownSeconds
            );

        public bool Chains => _chains;

        public bool AimsAtTarget => _aimsAtTarget;

        public float Reach => _reach;

        public float Width => _width;

        public float Spread => _spread;

        public int Count => _count;

        public float Speed => _speed;

        public int Damage => _damage;

        public bool LeavesPoison => _leavesPoison;

        public StoryEnemyKind SummonKind => _summonKind;

        public StrikeLook Look => _look;

        public float ExposeSeconds(bool hasHit) => hasHit && _exposesOnlyOnMiss ? 0f : _exposeSeconds;
    }
}

using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public class BossStompData
    {
        [SerializeField]
        private float _range = 5f;

        [SerializeField]
        private float _telegraphSeconds = 0.8f;

        [SerializeField]
        private float _recoverySeconds = 0.5f;

        [SerializeField]
        private float _cooldownSeconds = 2.5f;

        [SerializeField]
        private float _radius = 4f;

        [SerializeField]
        private int _damage = 25;

        public float Range => _range;

        public float TelegraphSeconds => _telegraphSeconds;

        public float RecoverySeconds => _recoverySeconds;

        public float CooldownSeconds => _cooldownSeconds;

        public float Radius => _radius;

        public int Damage => _damage;
    }
}

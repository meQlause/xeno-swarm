using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class SporeTuning
    {
        [SerializeField]
        private GameObject _cloud;

        [SerializeField]
        private float _cloudScale = 1f;

        [SerializeField]
        private float _radius = 2.2f;

        [SerializeField]
        private float _seconds = 4f;

        [SerializeField]
        private float _tickSeconds = 1f;

        [SerializeField]
        private int _damage = 6;

        public GameObject Cloud => _cloud;

        public float CloudScale => _cloudScale;

        public float Radius => _radius;

        public float Seconds => _seconds;

        public float TickSeconds => _tickSeconds;

        public int Damage => _damage;
    }
}

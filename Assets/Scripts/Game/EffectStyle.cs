using System;
using UnityEngine;

namespace ALS.Game
{
    [Serializable]
    public struct EffectStyle
    {
        [SerializeField]
        private Color _color;

        [SerializeField]
        private float _rate;

        [SerializeField]
        private float _size;

        [SerializeField]
        private float _lifetime;

        [SerializeField]
        private float _speed;

        [SerializeField]
        private float _gravity;

        [SerializeField]
        private float _radius;

        [SerializeField]
        private float _light;

        [SerializeField]
        private float _pulses;

        public Color Color => _color;

        public float Rate => _rate;

        public float Size => _size;

        public float Lifetime => _lifetime;

        public float Speed => _speed;

        public float Gravity => _gravity;

        public float Radius => _radius;

        public float Light => _light;

        public float Pulses => _pulses;
    }
}

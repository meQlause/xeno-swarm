using System;
using UnityEngine;

namespace ALS.Atmosphere
{
    [Serializable]
    public class WindSettings
    {
        [SerializeField]
        private float _headingDegrees = 60f;

        [SerializeField]
        private float _strength = 1f;

        [SerializeField]
        private float _speed = 1.4f;

        public float HeadingDegrees => _headingDegrees;

        public float Strength => _strength;

        public float Speed => _speed;
    }
}

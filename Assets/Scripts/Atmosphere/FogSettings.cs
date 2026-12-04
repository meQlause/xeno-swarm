using System;
using UnityEngine;

namespace ALS.Atmosphere
{
    [Serializable]
    public class FogSettings
    {
        [SerializeField]
        private bool _enabled = true;

        [SerializeField]
        private Color _color = new Color(0.2f, 0.15f, 0.24f);

        [SerializeField]
        private FogMode _mode = FogMode.Linear;

        [SerializeField]
        private float _density = 0.02f;

        [SerializeField]
        private float _startDistance = 20f;

        [SerializeField]
        private float _endDistance = 70f;

        public bool Enabled => _enabled;

        public Color Color => _color;

        public FogMode Mode => _mode;

        public float Density => _density;

        public float StartDistance => _startDistance;

        public float EndDistance => _endDistance;
    }
}

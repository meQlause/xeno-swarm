using System;
using UnityEngine;

namespace ALS.Atmosphere
{
    [Serializable]
    public class FlashlightSettings
    {
        [SerializeField]
        private bool _enabled = true;

        [SerializeField]
        private Color _color = new Color(1f, 0.93f, 0.8f);

        [SerializeField]
        private float _intensity = 6f;

        [SerializeField]
        private float _range = 14f;

        [SerializeField]
        private float _spotAngle = 70f;

        [SerializeField]
        private float _innerSpotAngle = 25f;

        public bool Enabled => _enabled;

        public Color Color => _color;

        public float Intensity => _intensity;

        public float Range => _range;

        public float SpotAngle => _spotAngle;

        public float InnerSpotAngle => _innerSpotAngle;
    }
}

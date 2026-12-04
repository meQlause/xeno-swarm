using System;
using UnityEngine;

namespace ALS.Atmosphere
{
    [Serializable]
    public class SunSettings
    {
        [SerializeField]
        private Color _color = new Color(1f, 0.55f, 0.28f);

        [SerializeField]
        private float _intensity = 1.6f;

        [SerializeField]
        private float _elevationDegrees = 14f;

        [SerializeField]
        private float _azimuthDegrees = 225f;

        public Color Color => _color;

        public float Intensity => _intensity;

        public float ElevationDegrees => _elevationDegrees;

        public float AzimuthDegrees => _azimuthDegrees;
    }
}

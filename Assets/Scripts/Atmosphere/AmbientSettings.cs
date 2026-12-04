using System;
using UnityEngine;

namespace ALS.Atmosphere
{
    [Serializable]
    public class AmbientSettings
    {
        [SerializeField]
        private Color _sky = new Color(0.22f, 0.2f, 0.38f);

        [SerializeField]
        private Color _equator = new Color(0.16f, 0.22f, 0.27f);

        [SerializeField]
        private Color _ground = new Color(0.1f, 0.09f, 0.12f);

        public Color Sky => _sky;

        public Color Equator => _equator;

        public Color Ground => _ground;
    }
}

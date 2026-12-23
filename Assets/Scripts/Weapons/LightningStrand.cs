using System;
using UnityEngine;

namespace ALS.Weapons
{
    [Serializable]
    public class LightningStrand
    {
        [SerializeField]
        private float _width = 0.2f;

        [SerializeField]
        private Color _color = Color.white;

        public float Width => _width;

        public Color Color => _color;
    }
}

using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class RouteStep
    {
        [SerializeField]
        private string _key;

        [SerializeField]
        private string _text;

        [SerializeField]
        private float _worldX;

        [SerializeField]
        private float _worldZ;

        [SerializeField]
        private bool _ghost;

        [SerializeField]
        private bool _optional;

        public string Key => _key;

        public string Text => _text;

        public float WorldX => _worldX;

        public float WorldZ => _worldZ;

        public bool IsGhost => _ghost;

        public bool IsPassable => _ghost || _optional;
    }
}

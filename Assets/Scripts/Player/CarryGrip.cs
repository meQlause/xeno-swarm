using System;
using UnityEngine;

namespace ALS.Player
{
    [Serializable]
    public struct CarryGrip
    {
        [SerializeField]
        private Vector3 _hand;

        [SerializeField]
        private Vector3 _angles;

        [SerializeField]
        private Vector3 _support;

        public CarryGrip(Vector3 hand, Vector3 angles, Vector3 support)
        {
            _hand = hand;
            _angles = angles;
            _support = support;
        }

        public Vector3 Hand => _hand;

        public Vector3 Angles => _angles;

        public Vector3 Support => _support;
    }
}

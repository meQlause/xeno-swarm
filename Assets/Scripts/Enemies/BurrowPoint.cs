using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public struct BurrowPoint
    {
        [SerializeField]
        private Transform _spawn;

        [SerializeField]
        private Transform _rumble;

        public Transform Spawn => _spawn;

        public Transform Rumble => _rumble;
    }
}

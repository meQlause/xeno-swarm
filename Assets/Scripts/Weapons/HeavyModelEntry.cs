using System;
using UnityEngine;

namespace ALS.Weapons
{
    [Serializable]
    public class HeavyModelEntry
    {
        [SerializeField]
        private string _weaponId;

        [SerializeField]
        private GameObject _model;

        public string WeaponId => _weaponId;

        public GameObject Model => _model;
    }
}

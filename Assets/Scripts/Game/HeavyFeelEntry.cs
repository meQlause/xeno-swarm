using System;
using ALS.Audio;
using UnityEngine;

namespace ALS.Game
{
    [Serializable]
    public class HeavyFeelEntry
    {
        [SerializeField]
        private string _weaponId;

        [SerializeField]
        private SoundId _sound;

        [SerializeField]
        private float _shake;

        public string WeaponId => _weaponId;

        public SoundId Sound => _sound;

        public float Shake => _shake;
    }
}

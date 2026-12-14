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
        private SoundId _reloadSound;

        [SerializeField]
        private float _shake;

        [SerializeField]
        private float _recoilKick = 0.08f;

        [SerializeField]
        private Color _muzzleColor = Color.white;

        [SerializeField]
        private bool _ejectsShell;

        public string WeaponId => _weaponId;

        public SoundId Sound => _sound;

        public SoundId ReloadSound => _reloadSound;

        public float Shake => _shake;

        public float RecoilKick => _recoilKick;

        public Color MuzzleColor => _muzzleColor;

        public bool EjectsShell => _ejectsShell;
    }
}

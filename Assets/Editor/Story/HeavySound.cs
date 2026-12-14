using ALS.Audio;
using UnityEngine;

namespace ALS.Editor
{
    public class HeavySound
    {
        public SoundId Sound { get; set; }

        public SoundId ReloadSound { get; set; }

        public string[] Clips { get; set; }

        public float Volume { get; set; }

        public float Pitch { get; set; }

        public float Cooldown { get; set; }

        public int Voices { get; set; }

        public float Shake { get; set; }

        public float RecoilKick { get; set; }

        public Color MuzzleColor { get; set; }

        public bool EjectsShell { get; set; }

        public string WeaponId { get; set; }
    }
}

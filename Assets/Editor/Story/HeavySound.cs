using ALS.Audio;

namespace ALS.Editor
{
    public class HeavySound
    {
        public SoundId Sound { get; set; }

        public string[] Clips { get; set; }

        public float Volume { get; set; }

        public float Pitch { get; set; }

        public float Cooldown { get; set; }

        public int Voices { get; set; }

        public float Shake { get; set; }

        public string WeaponId { get; set; }
    }
}

using ALS.Audio;

namespace ALS.Editor
{
    public static class WorldSounds
    {
        public static readonly HeavySound[] All =
        {
            Make(SoundId.CrateHit, "crate_hit", 0.8f),
            Make(SoundId.CrateBreak, "crate_break", 0.9f),
            Make(SoundId.BarrelHit, "barrel_hit", 0.8f),
            Make(SoundId.BarrelBreak, "barrel_break", 0.9f),
        };

        private static HeavySound Make(SoundId sound, string clip, float volume)
        {
            return new HeavySound
            {
                Sound = sound,
                Clips = new[] { clip },
                Volume = volume,
                Pitch = 1f,
                Cooldown = 0.05f,
                Voices = 3,
            };
        }
    }
}

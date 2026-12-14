using ALS.Audio;
using UnityEngine;

namespace ALS.Editor
{
    public static class HeavySounds
    {
        private static readonly string[] _blaster =
        {
            "blaster_shot_01",
            "blaster_shot_02",
            "blaster_shot_03",
            "blaster_shot_04",
        };

        public static readonly HeavySound[] All =
        {
            new HeavySound
            {
                WeaponId = "rifle",
                Sound = SoundId.RifleShot,
                ReloadSound = SoundId.ReloadMag,
                Clips = _blaster,
                Volume = 0.7f,
                Pitch = 0.78f,
                Cooldown = 0.04f,
                Voices = 6,
                Shake = 0.05f,
                RecoilKick = 0.06f,
                MuzzleColor = new Color(0.3f, 0.9f, 1f, 1f),
                EjectsShell = true,
            },
            new HeavySound
            {
                WeaponId = "shotgun",
                Sound = SoundId.ShotgunShot,
                ReloadSound = SoundId.ReloadShell,
                Clips = new[] { "shotgun_blast" },
                Volume = 0.9f,
                Pitch = 1f,
                Cooldown = 0.1f,
                Voices = 2,
                Shake = 0.22f,
                RecoilKick = 0.14f,
                MuzzleColor = new Color(1f, 0.7f, 0.2f, 1f),
                EjectsShell = true,
            },
            new HeavySound
            {
                WeaponId = "launcher",
                Sound = SoundId.LauncherShot,
                ReloadSound = SoundId.ReloadHeavy,
                Clips = new[] { "shotgun_blast" },
                Volume = 0.8f,
                Pitch = 0.55f,
                Cooldown = 0.15f,
                Voices = 2,
                Shake = 0.3f,
                RecoilKick = 0.15f,
                MuzzleColor = new Color(1f, 0.5f, 0.1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "railgun",
                Sound = SoundId.RailgunShot,
                ReloadSound = SoundId.ReloadTech,
                Clips = new[] { "blaster_shot_03" },
                Volume = 1f,
                Pitch = 0.4f,
                Cooldown = 0.2f,
                Voices = 2,
                Shake = 0.4f,
                RecoilKick = 0.15f,
                MuzzleColor = new Color(0.2f, 1f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "flamer",
                Sound = SoundId.FlamerShot,
                ReloadSound = SoundId.ReloadCanister,
                Clips = new[] { "weapon_overheat" },
                Volume = 0.5f,
                Pitch = 1.4f,
                Cooldown = 0.12f,
                Voices = 3,
                Shake = 0.03f,
                RecoilKick = 0.04f,
                MuzzleColor = new Color(1f, 0.45f, 0.05f, 1f),
            },
        };

        public static readonly HeavySound[] Reloads =
        {
            MakeReload(SoundId.ReloadMag, "reload_mag", 0.75f),
            MakeReload(SoundId.ReloadShell, "reload_shell", 0.8f),
            MakeReload(SoundId.ReloadCanister, "reload_canister", 0.75f),
            MakeReload(SoundId.ReloadHeavy, "reload_heavy", 0.85f),
            MakeReload(SoundId.ReloadTech, "reload_tech", 0.75f),
        };

        private static HeavySound MakeReload(SoundId sound, string clip, float volume)
        {
            return new HeavySound
            {
                Sound = sound,
                Clips = new[] { clip },
                Volume = volume,
                Pitch = 1f,
                Cooldown = 0.1f,
                Voices = 2,
            };
        }
    }
}

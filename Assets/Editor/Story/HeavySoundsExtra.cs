using ALS.Audio;
using ALS.Core;
using UnityEngine;

namespace ALS.Editor
{
    public static class HeavySoundsExtra
    {
        public static readonly HeavySound[] All =
        {
            new HeavySound
            {
                WeaponId = WeaponIds.Pistol,
                Sound = SoundId.PistolShot,
                ReloadSound = SoundId.ReloadMag,
                Clips = new[] { "pistol_shot_01", "pistol_shot_02" },
                Volume = 0.72f,
                Pitch = 1f,
                Cooldown = 0.03f,
                Voices = 6,
                Shake = 0.04f,
                RecoilKick = 0.05f,
                MuzzleColor = new Color(0.2f, 0.9f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "arcgun",
                Sound = SoundId.ArcGunShot,
                ReloadSound = SoundId.ReloadTech,
                Clips = new[] { "arcgun_shot_01", "arcgun_shot_02" },
                Volume = 0.8f,
                Pitch = 1f,
                Cooldown = 0.08f,
                Voices = 3,
                Shake = 0.12f,
                RecoilKick = 0.08f,
                MuzzleColor = new Color(0.35f, 0.85f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "cryo",
                Sound = SoundId.CryoShot,
                ReloadSound = SoundId.ReloadCanister,
                Clips = new[] { "cryo_shot_01" },
                Volume = 0.6f,
                Pitch = 1f,
                Cooldown = 0.1f,
                Voices = 3,
                Shake = 0.03f,
                RecoilKick = 0.04f,
                MuzzleColor = new Color(0.6f, 0.95f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "sawlauncher",
                Sound = SoundId.SawLauncherShot,
                ReloadSound = SoundId.ReloadHeavy,
                Clips = new[] { "saw_shot_01" },
                Volume = 0.85f,
                Pitch = 1f,
                Cooldown = 0.12f,
                Voices = 3,
                Shake = 0.16f,
                RecoilKick = 0.11f,
                MuzzleColor = new Color(1f, 0.65f, 0.2f, 1f),
            },
            new HeavySound
            {
                WeaponId = "minigun",
                Sound = SoundId.MinigunShot,
                ReloadSound = SoundId.ReloadHeavy,
                Clips = new[] { "minigun_shot_01", "minigun_shot_02" },
                Volume = 0.65f,
                Pitch = 1f,
                Cooldown = 0.03f,
                Voices = 6,
                Shake = 0.07f,
                RecoilKick = 0.07f,
                MuzzleColor = new Color(1f, 0.85f, 0.35f, 1f),
                EjectsShell = true,
            },
            new HeavySound
            {
                WeaponId = "minelayer",
                Sound = SoundId.MineLayerShot,
                ReloadSound = SoundId.ReloadHeavy,
                Clips = new[] { "mine_shot_01" },
                Volume = 0.8f,
                Pitch = 1f,
                Cooldown = 0.12f,
                Voices = 3,
                Shake = 0.08f,
                RecoilKick = 0.06f,
                MuzzleColor = new Color(1f, 0.3f, 0.2f, 1f),
            },
            new HeavySound
            {
                WeaponId = "blackhole",
                Sound = SoundId.BlackHoleShot,
                ReloadSound = SoundId.ReloadTech,
                Clips = new[] { "blackhole_shot_01" },
                Volume = 0.9f,
                Pitch = 1f,
                Cooldown = 0.2f,
                Voices = 2,
                Shake = 0.25f,
                RecoilKick = 0.13f,
                MuzzleColor = new Color(0.55f, 0.25f, 1f, 1f),
            },
            new HeavySound
            {
                WeaponId = "drone",
                Sound = SoundId.DroneShot,
                ReloadSound = SoundId.ReloadTech,
                Clips = new[] { "drone_shot_01" },
                Volume = 0.8f,
                Pitch = 1f,
                Cooldown = 0.2f,
                Voices = 2,
                Shake = 0.06f,
                RecoilKick = 0.05f,
                MuzzleColor = new Color(0.25f, 0.95f, 1f, 1f),
            },
        };
    }
}

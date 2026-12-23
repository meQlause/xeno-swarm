using System.Collections.Generic;
using ALS.Audio;
using ALS.Enemies;

namespace ALS.Game
{
    public static class StrikeSounds
    {
        private static readonly Dictionary<StrikeSound, SoundId> _ids = new Dictionary<StrikeSound, SoundId>
        {
            [StrikeSound.ClawSwipe] = SoundId.CrawlerAttack,
            [StrikeSound.AcidCharge] = SoundId.AcidCharge,
            [StrikeSound.AcidSpit] = SoundId.AcidSpit,
            [StrikeSound.AcidSplash] = SoundId.AcidSplash,
            [StrikeSound.GroundCrack] = SoundId.GroundCrack,
            [StrikeSound.Eruption] = SoundId.Eruption,
            [StrikeSound.SporeHiss] = SoundId.SporeHiss,
            [StrikeSound.SporeBurst] = SoundId.SporeBurst,
            [StrikeSound.ShellGrind] = SoundId.ShellGrind,
            [StrikeSound.ShellSlam] = SoundId.ShellSlam,
            [StrikeSound.StalkerHiss] = SoundId.StalkerHiss,
            [StrikeSound.StalkerSlash] = SoundId.StalkerSlash,
            [StrikeSound.HollowWail] = SoundId.HollowWail,
            [StrikeSound.HollowGrasp] = SoundId.HollowGrasp,
            [StrikeSound.FleshTear] = SoundId.FleshTear,
            [StrikeSound.MimicBite] = SoundId.MimicBite,
            [StrikeSound.BroodCall] = SoundId.BroodCall,
            [StrikeSound.TitanStomp] = SoundId.BossStomp,
            [StrikeSound.TitanSpit] = SoundId.BossSpit,
            [StrikeSound.RootCreak] = SoundId.RootCreak,
            [StrikeSound.RootSpear] = SoundId.RootSpear,
            [StrikeSound.SporeWave] = SoundId.SporeWave,
            [StrikeSound.SandRumble] = SoundId.SandRumble,
            [StrikeSound.SandBlast] = SoundId.SandBlast,
            [StrikeSound.SandWave] = SoundId.SandWave,
            [StrikeSound.GlassShot] = SoundId.GlassShot,
            [StrikeSound.GlassRain] = SoundId.GlassRain,
            [StrikeSound.WardenGrowl] = SoundId.WardenGrowl,
            [StrikeSound.ChitinSwing] = SoundId.ChitinSwing,
            [StrikeSound.BoneVolley] = SoundId.BoneVolley,
            [StrikeSound.ChitinSlam] = SoundId.ChitinSlam,
            [StrikeSound.HairLash] = SoundId.HairLash,
            [StrikeSound.GhostGrab] = SoundId.GhostGrab,
            [StrikeSound.Whisper] = SoundId.Whisper,
            [StrikeSound.MemoryFade] = SoundId.MemoryFade,
            [StrikeSound.MemoryFall] = SoundId.MemoryFall,
            [StrikeSound.FleshSlam] = SoundId.FleshSlam,
            [StrikeSound.BloodSpit] = SoundId.BloodSpit,
            [StrikeSound.VeinLash] = SoundId.VeinLash,
            [StrikeSound.Heartbeat] = SoundId.Heartbeat,
        };

        public static SoundId IdOf(StrikeSound sound) => _ids[sound];
    }
}

using ALS.Audio;
using ALS.Feedback;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public readonly struct SkillOutputs
    {
        public SkillOutputs(SfxPlayer sfx, CameraShaker shaker, BannerView banner, SkinnedMeshRenderer[] bodies)
        {
            Sfx = sfx;
            Shaker = shaker;
            Banner = banner;
            Bodies = bodies;
        }

        public SfxPlayer Sfx { get; }

        public CameraShaker Shaker { get; }

        public BannerView Banner { get; }

        public SkinnedMeshRenderer[] Bodies { get; }
    }
}

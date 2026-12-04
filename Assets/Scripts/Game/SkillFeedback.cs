using ALS.Audio;
using ALS.Feedback;
using ALS.UI;

namespace ALS.Game
{
    public readonly struct SkillFeedback
    {
        public SkillFeedback(SfxPlayer sfx, CameraShaker shaker, BannerView banner, SkillFx effects)
        {
            Sfx = sfx;
            Shaker = shaker;
            Banner = banner;
            Effects = effects;
        }

        public SfxPlayer Sfx { get; }

        public CameraShaker Shaker { get; }

        public BannerView Banner { get; }

        public SkillFx Effects { get; }
    }
}

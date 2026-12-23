using ALS.Core;

namespace ALS.Weapons
{
    public readonly struct ShotEffects
    {
        private readonly EffectPool _ignited;

        public ShotEffects(EffectPool hit, EffectPool ignited, EffectPool blast, LightningPool arcs)
        {
            Hit = hit;
            _ignited = ignited;
            Blast = blast;
            Arcs = arcs;
        }

        public EffectPool Hit { get; }

        public EffectPool Blast { get; }

        public LightningPool Arcs { get; }

        public EffectPool ImpactFor(SignatureMod mod) =>
            SignatureRules.HitKind(mod) == DamageKind.Fire ? _ignited : Hit;
    }
}

using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct HeavyEffects
    {
        private readonly ParticleSystem _muzzle;
        private readonly ParticleSystem _impact;
        private readonly ParticleSystem _blast;

        public HeavyEffects(ParticleSystem muzzle, ParticleSystem impact, ParticleSystem blast)
        {
            _muzzle = muzzle;
            _impact = impact;
            _blast = blast;
        }

        public ParticleSystem MuzzleFor(ShotLook look) => look != null ? Pick(look.Muzzle, _muzzle) : _muzzle;

        public ParticleSystem ImpactFor(ShotLook look) => look != null ? Pick(look.Impact, _impact) : _impact;

        public ParticleSystem IgnitedFor(ShotLook look) =>
            look != null ? Pick(look.IgnitedImpact, ImpactFor(look)) : _impact;

        public ParticleSystem BlastFor(ShotLook look) => look != null ? Pick(look.Blast, _blast) : _blast;

        private static ParticleSystem Pick(ParticleSystem preferred, ParticleSystem fallback) =>
            preferred != null ? preferred : fallback;
    }
}

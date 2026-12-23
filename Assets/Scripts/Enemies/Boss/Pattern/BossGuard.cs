using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossGuard : IDamageGuard
    {
        private readonly BossWeakSpot _weakSpot;
        private readonly Transform _body;

        internal BossGuard(BossWeakSpot weakSpot, Transform body)
        {
            _weakSpot = weakSpot;
            _body = body;
        }

        public DamageInfo Filter(DamageInfo info)
        {
            var scale = _weakSpot.Scale(_body.forward, info.Direction);
            return Mathf.Approximately(scale, 1f)
                ? info
                : info.WithAmount(Mathf.Max(1, Mathf.RoundToInt(info.Amount * scale)));
        }
    }
}

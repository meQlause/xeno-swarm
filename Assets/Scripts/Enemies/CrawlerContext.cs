using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct CrawlerContext
    {
        public CrawlerContext(
            Transform target,
            IMeleeReach reach,
            CrawlerEffects effects,
            Action<Vector3, Vector3> fireAcid
        )
        {
            Target = target;
            Victim = target.GetComponent<IDamageable>();
            Reach = reach;
            Effects = effects;
            FireAcid = fireAcid;
        }

        public Transform Target { get; }

        public IDamageable Victim { get; }

        public IMeleeReach Reach { get; }

        public CrawlerEffects Effects { get; }
        public Action<Vector3, Vector3> FireAcid { get; }
    }
}

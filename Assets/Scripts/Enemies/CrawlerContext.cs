using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct CrawlerContext
    {
        public CrawlerContext(
            PlayerTargets targets,
            CrawlerEffects effects,
            AlienWorld world,
            Action<Vector3, Vector3> fireAcid
        )
        {
            Targets = targets;
            Effects = effects;
            World = world;
            FireAcid = fireAcid;
        }

        public PlayerTargets Targets { get; }

        public CrawlerEffects Effects { get; }

        public AlienWorld World { get; }

        public Action<Vector3, Vector3> FireAcid { get; }
    }
}

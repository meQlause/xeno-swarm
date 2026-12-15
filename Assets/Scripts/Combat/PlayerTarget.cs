using ALS.Core;
using UnityEngine;

namespace ALS.Combat
{
    public readonly struct PlayerTarget
    {
        private readonly IMeleeReach _reach;

        public PlayerTarget(Transform body, IDamageable victim, IMeleeReach reach)
        {
            Body = body;
            Victim = victim;
            _reach = reach;
        }

        public Transform Body { get; }

        public IDamageable Victim { get; }

        public Vector3 Position => Body.position;

        public bool IsOutOfReach => _reach != null && _reach.IsOutOfReach;
    }
}

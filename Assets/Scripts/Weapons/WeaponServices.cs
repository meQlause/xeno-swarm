using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct WeaponServices
    {
        public WeaponServices(DamageRules rules, IRandomSource random, StatModifiers stats, Transform camera)
        {
            Rules = rules;
            Random = random;
            Stats = stats;
            Camera = camera;
            OnBlast = null;
        }

        private WeaponServices(WeaponServices source, Action<Vector3, float, DamageKind> onBlast)
        {
            Rules = source.Rules;
            Random = source.Random;
            Stats = source.Stats;
            Camera = source.Camera;
            OnBlast = onBlast;
        }

        public DamageRules Rules { get; }

        public IRandomSource Random { get; }

        public StatModifiers Stats { get; }

        public Transform Camera { get; }

        public Action<Vector3, float, DamageKind> OnBlast { get; }

        public WeaponServices WithBlast(Action<Vector3, float, DamageKind> onBlast)
        {
            return new WeaponServices(this, onBlast);
        }
    }
}

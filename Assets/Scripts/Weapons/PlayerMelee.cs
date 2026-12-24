using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class PlayerMelee : MonoBehaviour
    {
        private const float StaggerSlowScale = 0.4f;
        private const float StaggerSlowSeconds = 0.25f;
        private const int HitCapacity = 32;

        private readonly Cooldown _cooldown = new Cooldown();
        private readonly Collider[] _hits = new Collider[HitCapacity];

        [SerializeField]
        private float _range = 2.4f;

        [SerializeField]
        private float _arcDegrees = 110f;

        [SerializeField]
        private int _damage = 18;

        [SerializeField]
        private float _knockback = 5.5f;

        [SerializeField]
        private float _cooldownSeconds = 0.65f;

        [SerializeField]
        private LayerMask _enemyMask = 1 << 8;

        private IAimSource _aim;
        private WeaponMount _weapon;
        private Func<Vector3, Vector3, bool> _remoteProbe;
        private AbilityCharge _lastCharge;

        public event Action Struck;
        public event Action<Vector3, Vector3> StruckAt;
        public event Action<AbilityCharge> ChargeChanged;

        public AbilityCharge Charge => _cooldown.Charge;
        public bool IsReady => _cooldown.IsReady;
        public int Damage => _damage;
        public float Knockback => _knockback;
        public float Range => _range;
        public float ArcDegrees => _arcDegrees;
        public float CooldownSeconds => _cooldownSeconds;

        public void SetEnemyMask(LayerMask enemyMask) => _enemyMask = enemyMask;

        public void Bind(IAimSource aim, WeaponMount weapon)
        {
            _aim = aim;
            _weapon = weapon;
        }

        public void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
            RaiseCharge();
        }

        public void UseRemoteTargets(Func<Vector3, Vector3, bool> probe) => _remoteProbe = probe;

        public bool HasTargetInArc(Vector3 origin, Vector3 forward)
        {
            if (_remoteProbe != null)
            {
                return _remoteProbe(origin, forward);
            }

            var direction = MeleeArc.FlatForward(forward, transform.forward);
            var count = OverlapTargets(origin);
            for (var index = 0; index < count; index++)
            {
                var hit = _hits[index];
                if (
                    hit != null
                    && MeleeArc.IsWithinArc(hit.transform.position - origin, direction, _range, _arcDegrees)
                )
                {
                    return true;
                }
            }

            return false;
        }

        public void Strike(Vector3 origin, Vector3 direction)
        {
            var count = OverlapTargets(origin);
            for (var index = 0; index < count; index++)
            {
                var hit = _hits[index];
                if (hit == null)
                {
                    continue;
                }

                var offset = hit.transform.position - origin;
                if (MeleeArc.IsWithinArc(offset, direction, _range, _arcDegrees))
                {
                    ApplyHit(hit, offset, direction);
                }
            }
        }

        public bool TryStrike(Vector3 origin, Vector3 forward)
        {
            if (!_cooldown.IsReady)
            {
                return false;
            }

            _cooldown.Start(_cooldownSeconds);
            RaiseCharge();
            var direction = MeleeArc.FlatForward(forward, transform.forward);
            Strike(origin, direction);
            Struck?.Invoke();
            StruckAt?.Invoke(origin, direction);
            return true;
        }

        public bool TryAutoStrike(Vector3 origin, Vector3 forward, bool isWeaponBlocked) =>
            isWeaponBlocked && _cooldown.IsReady && HasTargetInArc(origin, forward) && TryStrike(origin, forward);

        public bool TryFallbackStrike(IAimSource aim, WeaponMount weapon) =>
            aim != null
            && weapon != null
            && aim.IsAiming
            && !weapon.IsSuppressed
            && TryAutoStrike(aim.Body.position, aim.AimDirection, weapon.IsEmpty || weapon.IsReloading);

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            Tick(deltaTime);
            TryFallbackStrike(_aim, _weapon);
        }

        private int OverlapTargets(Vector3 origin) => Physics.OverlapSphereNonAlloc(origin, _range, _hits, _enemyMask);

        private void ApplyHit(Collider hit, Vector3 offset, Vector3 fallbackDirection)
        {
            offset.y = 0f;
            var hitDirection = offset.sqrMagnitude > 0.0001f ? offset.normalized : fallbackDirection;
            if (hit.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.ReceiveDamage(
                    new DamageInfo(_damage, false, hit.transform.position, hitDirection).WithTeam(DamageTeam.Players)
                );
            }

            if (hit.TryGetComponent<IStaggerable>(out var staggerable))
            {
                var impulse = new StaggerImpulse(hitDirection * _knockback, StaggerSlowScale, StaggerSlowSeconds);
                staggerable.Stagger(impulse);
            }
        }

        private void RaiseCharge()
        {
            var charge = Charge;
            if (!charge.IsSameAs(_lastCharge))
            {
                _lastCharge = charge;
                ChargeChanged?.Invoke(charge);
            }
        }
    }
}

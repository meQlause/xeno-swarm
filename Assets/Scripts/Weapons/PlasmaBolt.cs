using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class PlasmaBolt : MonoBehaviour
    {
        [SerializeField]
        private TrailRenderer _trail;

        [SerializeField]
        private Transform _visual;

        private WeaponData _data;
        private WeaponServices _services;
        private BoltBlast _blast;
        private BoltCaster _caster;
        private BoltGround _ground;
        private ChainArcBurst _chainArc;
        private Transform _shooter;
        private ShotEffects _effects;
        private Action<PlasmaBolt> _release;
        private Vector3 _direction;
        private float _travelled;
        private float _damageBonus;
        private float _damageMultiplier = 1f;
        private int _pierceLeft;
        private bool _isExplosive;
        private bool _isStaggering;
        private bool _isCharged;
        private SignatureMod _signatureMod;
        private BoltLook _look;

        public void Initialize(
            WeaponData data,
            WeaponServices services,
            ShotEffects effects,
            Action<PlasmaBolt> release
        )
        {
            _data = data;
            _services = services;
            _blast = new BoltBlast(data, services.Rules, services.OnBlast);
            _caster = new BoltCaster(data);
            _ground = new BoltGround(data.GroundMask, data.GroundProbeRise, data.GroundProbeRange);
            _chainArc = new ChainArcBurst(data, services, effects);
            _effects = effects;
            _release = release;
            _look ??= new BoltLook(_visual, _trail);
        }

        public void ApplyStyle(string weaponId, Material trail) =>
            _look?.Apply(BoltStyleCatalog.For(weaponId), trail);

        public void SetSignature(SignatureMod mod, bool isCharged)
        {
            _signatureMod = mod;
            _isCharged = isCharged;
        }

        public void Launch(Vector3 origin, Vector3 aim, Transform shooter)
        {
            _shooter = shooter;
            _travelled = 0f;
            _pierceLeft = _data.BasePierce + _services.Stats.Pierce + SignatureRules.BonusPierce(_signatureMod);
            _damageBonus = _services.Stats.DamageBonus;
            _damageMultiplier = SignatureRules.DamageMultiplier(_signatureMod, _isCharged);
            _isExplosive = _services.Stats.HasExplosion;
            _isStaggering = _data.AlwaysStagger || _services.Stats.IsActive(UpgradeEffect.StaggerShot);
            _direction = BoltRules.FlightDirection(aim, FlightSlope(shooter.position, aim));
            var flightHeight =
                Mathf.Max(shooter.position.y, _ground.Height(origin, shooter.position.y)) + _data.BoltHeight;
            var gameplayOrigin = new Vector3(origin.x, flightHeight, origin.z);
            transform.SetPositionAndRotation(gameplayOrigin, Quaternion.LookRotation(_direction));
            _look?.Reset(origin.y - flightHeight);
            _trail.Clear();
            _trail.emitting = true;
        }

        private float FlightSlope(Vector3 feet, Vector3 aim)
        {
            var ahead = feet + (new Vector3(aim.x, 0f, aim.z).normalized * _data.ProbeAhead);
            var rise = new Vector2(_ground.Height(feet, feet.y), _ground.Height(ahead, feet.y));
            return BoltRules.Slope(rise.x, rise.y, _data.ProbeAhead, _data.MaxSlope);
        }

        private void Update()
        {
            var distance = Mathf.Min(_data.BoltSpeed * Time.deltaTime, _data.Range - _travelled);
            var origin = transform.position;
            if (_caster.TryCast(new BoltPath(origin, _direction, distance), _shooter, out var hit))
            {
                Strike(hit);
                return;
            }

            transform.position = origin + (_direction * distance);
            _look?.Step(Time.deltaTime);
            _travelled += distance;
            if (_travelled >= _data.Range)
            {
                Release();
            }
        }

        private void Release()
        {
            _signatureMod = SignatureMod.None;
            _isCharged = false;
            _trail.emitting = false;
            _trail.Clear();
            _release(this);
        }

        private void Strike(BoltHit hit)
        {
            var point = ImpactPoint(hit);
            var isDamageable = BoltBlast.TryDamageable(hit.Collider, out var target);
            if (isDamageable)
            {
                DeliverStrike(hit, target, point);
            }

            _effects.ImpactFor(_signatureMod).Play(point, Quaternion.LookRotation(hit.Normal));
            Splash(hit);
            if (isDamageable && _pierceLeft > 0 && CanPierce(hit.Collider))
            {
                _pierceLeft--;
                transform.position += hit.Travel;
                _travelled += hit.Travel.magnitude;
                return;
            }

            Release();
        }

        private void DeliverStrike(BoltHit hit, IDamageable target, Vector3 point)
        {
            var stats = _services.Stats;
            var hitStats = new HitStats(
                _data.Damage,
                _damageBonus,
                _data.CritChance + stats.CritChanceBonus,
                _data.CritMultiplier + stats.CritMultiplierBonus
            );
            var kind = SignatureRules.HitKind(_signatureMod);
            var info = _services.Rules.Roll(hitStats, point, _direction).WithKind(kind);
            if (_damageMultiplier > 1f)
            {
                info = info.WithAmount(Mathf.RoundToInt(info.Amount * _damageMultiplier));
            }

            target.ReceiveDamage(info);
            var isWet = false;
            if (hit.Collider.TryGetComponent<IStatusTarget>(out var statusTarget))
            {
                isWet = statusTarget.IsWet;
                if (kind != DamageKind.Plasma)
                {
                    statusTarget.ApplyElement(kind, 1f);
                }
            }

            if (_signatureMod == SignatureMod.ChainArc)
            {
                _chainArc.Trigger(point, hit.Collider, _damageBonus, isWet);
            }
        }

        private void Splash(BoltHit hit)
        {
            if (_isExplosive)
            {
                _blast.Detonate(hit.Point, _damageBonus);
            }

            if (!_isStaggering || !hit.Collider.TryGetComponent<IStaggerable>(out var target))
            {
                return;
            }

            var push = new Vector3(_direction.x, 0f, _direction.z).normalized * _data.StaggerDistance;
            target.Stagger(new StaggerImpulse(push, _data.StaggerSlowScale, _data.StaggerSeconds));
        }

        private bool CanPierce(Collider struck)
        {
            var isEnemy = (_data.EnemyMask.value & (1 << struck.gameObject.layer)) != 0;
            return BoltRules.CanPierce(isEnemy, _data.PiercesEnemiesOnly);
        }

        private Vector3 ImpactPoint(BoltHit hit)
        {
            var tip = _visual.position + hit.Travel;
            return BoltImpact.Resolve(hit.Collider, _services.Camera.position, tip, hit.Point);
        }
    }
}

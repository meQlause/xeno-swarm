using System;
using ALS.Combat;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerController : MonoBehaviour, IStaggerable, ILurable, IStatusTarget
    {
        private const int HeavyBlastMultiplier = 2;

        [SerializeField]
        private HealthComponent _healthComponent;

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private Collider _body;

        [SerializeField]
        private Renderer _renderer;

        [SerializeField]
        private Transform _armature;

        [SerializeField]
        private GameObject _contactShadow;

        private EnemyData _data;
        private CrawlerContext _context;
        private Action<CrawlerController> _release;
        private CrawlerSteering _steering;
        private CrawlerCombat _combat;
        private CrawlerLocomotion _locomotion;
        private CrawlerVisuals _visuals;
        private CrawlerStatus _status;
        private CrawlerCorpse _corpse;
        private FlowLayer _flow;
        private NeighbourSensor _sensor;
        private float _speed;
        private float _yawRate;
        private bool _isDead;

        public event Action<DamageInfo> Damaged;
        public event Action<Vector3> Died;
        public event Action<Vector3, DamageKind, bool> DiedWithKind;
        public event Action<Vector3> Attacked;
        public bool IsFrozen => _status.IsFrozen;
        public bool IsWet => _status.IsWet;
        public bool IsOiled => _status.IsOiled;
        public DamageKind LastDamageKind => _status.LastDamageKind;
        public int EnemyId { get; set; }
        public StoryEnemyKind Kind => _combat.Kind;
        public GhostState GhostState => GhostRules.StateOf(_isDead, _combat.Phase);
        internal CrawlerVisuals Visuals => _visuals;

        public void Initialize(
            EnemyData data,
            CrawlerContext context,
            FlowLayer flow,
            Action<CrawlerController> release
        )
        {
            _data = data;
            _context = context;
            _flow = flow;
            _release = release;
            _steering = new CrawlerSteering(data.SeparationRadius, data.SeparationWeight);
            _locomotion = new CrawlerLocomotion(data.Feel, data.TurnSpeed, data.Knockback, data.HitFlashSeconds);
            _visuals = new CrawlerVisuals(_animator, _renderer, _armature, data);
            _combat = new CrawlerCombat(data, context, _visuals);
            _status = new CrawlerStatus();
            _corpse = new CrawlerCorpse(_visuals.Pose, context.Effects, data.CorpseSeconds);
            _sensor = new NeighbourSensor(data.SeparationRadius, data.NeighbourMask, data.NeighbourCapacity);
            _healthComponent.Health.Damaged += OnDamaged;
            _healthComponent.Health.Died += OnDied;
        }

        public void SetStoryRole(StoryEnemyKind kind, GameObject model, ISpawner spawner)
        {
            _combat.Reset(kind);
            _visuals.ShowModel(kind, model, spawner);
            if (_contactShadow != null)
            {
                _contactShadow.SetActive(ContactShadowRules.ShowsContactShadow(kind));
            }
        }

        public void Activate(Vector3 position, int hp, float speed, CrawlerVariation variation)
        {
            transform.position = _flow.Grounded(position, _data.GroundHeight);
            _speed = speed * variation.Speed;
            _isDead = false;
            _status.Reset();
            _corpse.Begin();
            _locomotion.Reset();
            _visuals.Begin(_speed, variation);
            _body.enabled = true;
            _healthComponent.ResetHealth(hp);
        }

        public void ActivateGhost(Vector3 position, CrawlerVariation variation)
        {
            Activate(position, 1, 0f, variation);
            _body.enabled = false;
            enabled = false;
        }

        public void Stagger(StaggerImpulse impulse)
        {
            _status.Apply(impulse);
            _locomotion.Push(impulse.Push);
        }

        public void Lure(Vector3 point, float seconds) => _status.Lure(point, seconds);

        public void ApplyElement(DamageKind kind, float intensity)
        {
            _status.ApplyElement(kind, intensity);
            _healthComponent.Health.SetVulnerability(_status.DamageTakenMultiplier);
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (_isDead)
            {
                if (_corpse.Tick(deltaTime, transform))
                {
                    _release(this);
                }

                return;
            }

            _status.Tick(deltaTime, _healthComponent.Health, transform.position);
            _visuals.Tick(deltaTime, _speed * _status.SpeedScale, _status.IsStopped);
            if (!_isDead && _context.Targets.TryGetNearest(transform.position, out var target))
            {
                ChaseOrAttack(deltaTime, target);
            }
        }

        private void ChaseOrAttack(float deltaTime, PlayerTarget target)
        {
            var toTarget = target.Position - transform.position;
            toTarget.y = 0f;
            var isInRange = _combat.InRange(_status.IsStopped, toTarget, transform.position, target);
            if (_combat.Advance(deltaTime, isInRange))
            {
                Attacked?.Invoke(transform.position);
                _combat.Strike(transform.position, toTarget, target);
            }

            var isHolding = isInRange || _combat.Phase == AttackPhase.WindUp;
            var heading = isHolding ? _locomotion.Hold(toTarget) : Walk(deltaTime, target.Position);
            transform.position = _flow.Grounded(
                transform.position + _locomotion.KickStep(deltaTime),
                _data.GroundHeight
            );
            _yawRate = _locomotion.Turn(transform, heading, deltaTime);
        }

        private void LateUpdate() => _visuals.StepPose(Time.deltaTime, _yawRate, _combat.Phase);

        private Vector3 Walk(float deltaTime, Vector3 targetPosition)
        {
            var position = transform.position;
            var neighbours = _sensor.Gather(position, _body);
            var target = _status.HasLure ? _status.LurePoint : targetPosition;
            var goal = position + _flow.Heading(position, target);
            var desired = _steering.Compute(position, goal, neighbours, _speed * _status.SpeedScale);
            var velocity = _locomotion.Advance(deltaTime, desired);
            transform.position = position + (velocity * deltaTime);
            return velocity;
        }

        private void OnDamaged(DamageInfo info)
        {
            _status.RecordHit(info, _data.Damage * HeavyBlastMultiplier);
            Damaged?.Invoke(info);
            _visuals.PlayHit(info.IsCrit);
            var direction = info.Direction;
            direction.y = 0f;
            _locomotion.Hit(direction);
        }

        private void OnDied()
        {
            _isDead = true;
            _body.enabled = false;
            _visuals.PlayDeath(transform.InverseTransformDirection(_locomotion.Kick));
            Died?.Invoke(transform.position);
            DiedWithKind?.Invoke(transform.position, _status.LastDamageKind, _status.IsHeavyBlast);
        }
    }
}

using System;
using ALS.Combat;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerController : MonoBehaviour, IStaggerable, ILurable
    {
        private static readonly int _attackId = Animator.StringToHash("Attack");
        private static readonly int _hitId = Animator.StringToHash("Hit");
        private static readonly int _deathId = Animator.StringToHash("Death");
        private static readonly int _walkId = Animator.StringToHash("Walk");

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

        private EnemyData _data;
        private CrawlerContext _context;
        private Action<CrawlerController> _release;
        private CrawlerSteering _steering;
        private CrawlerAttack _attack;
        private CrawlerLocomotion _locomotion;
        private CrawlerPose _pose;
        private CrawlerStatus _status;
        private CrawlerCorpse _corpse;
        private FlowLayer _flow;
        private HitFlash _flash;
        private ArmatureRig _rig;
        private NeighbourSensor _sensor;
        private AttackPhase _lastPhase;
        private float _speed;
        private float _bodyScale;
        private float _yawRate;
        private bool _isDead;

        public event Action<DamageInfo> Damaged;

        public event Action<Vector3> Died;

        public event Action<Vector3> Attacked;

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
            _attack = new CrawlerAttack(data.WindUpSeconds, data.CooldownSeconds);
            _locomotion = new CrawlerLocomotion(data.Feel, data.TurnSpeed, data.Knockback, data.HitFlashSeconds);
            _pose = new CrawlerPose(data.Feel, data.WindUpSeconds);
            _status = new CrawlerStatus();
            _corpse = new CrawlerCorpse(_pose, context.Effects, data.CorpseSeconds);
            _sensor = new NeighbourSensor(data.SeparationRadius, data.NeighbourMask, data.NeighbourCapacity);
            _flash = new HitFlash(_renderer, data.FlashColor, data.HitFlashSeconds);
            _rig = new ArmatureRig(_armature);
            _healthComponent.Health.Damaged += OnDamaged;
            _healthComponent.Health.Died += OnDied;
        }

        public void Activate(Vector3 position, int hp, float speed, CrawlerVariation variation)
        {
            transform.position = _flow.Grounded(position, _data.GroundHeight);
            _speed = speed * variation.Speed;
            _bodyScale = variation.Scale;
            _isDead = false;
            _status.Reset();
            _corpse.Begin();
            _lastPhase = AttackPhase.Chase;
            _flash.Clear();
            _attack.Reset();
            _locomotion.Reset();
            _pose.Begin();
            _animator.speed = _speed / _data.Feel.ClipSpeed;
            _animator.Play(_walkId, 0, variation.CycleOffset);
            _body.enabled = true;
            _healthComponent.ResetHealth(hp);
        }

        public void Stagger(StaggerImpulse impulse)
        {
            _status.Apply(impulse);
            _locomotion.Push(impulse.Push);
        }

        public void Lure(Vector3 point, float seconds) => _status.Lure(point, seconds);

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

            _flash.Tick(deltaTime);
            _status.Tick(deltaTime);
            var toTarget = _context.Target.position - transform.position;
            toTarget.y = 0f;
            var isInRange =
                !_status.IsStunned
                && !_context.Reach.IsOutOfReach
                && toTarget.sqrMagnitude <= _data.AttackRange * _data.AttackRange;
            var phase = _attack.Tick(deltaTime, isInRange);
            React(phase, toTarget);
            var isAttacking = isInRange || phase == AttackPhase.WindUp;
            var heading = isAttacking ? _locomotion.Hold(toTarget) : Walk(deltaTime);
            transform.position = _flow.Grounded(
                transform.position + _locomotion.KickStep(deltaTime),
                _data.GroundHeight
            );
            _yawRate = _locomotion.Turn(transform, heading, deltaTime);
        }

        private void LateUpdate()
        {
            _pose.Step(Time.deltaTime, _yawRate, _attack.Phase);
            if (_pose.NeedsApply)
            {
                var euler = new Vector3(_pose.SpinDegrees, 0f, _pose.RollDegrees);
                _rig.Apply(_pose.Offset, euler, _bodyScale * _pose.Scale.x);
            }
        }

        private void React(AttackPhase phase, Vector3 toTarget)
        {
            if (phase == AttackPhase.WindUp && _lastPhase != AttackPhase.WindUp)
            {
                _animator.Play(_attackId, 0, 0f);
            }
            else if (phase == AttackPhase.Strike)
            {
                var point = _context.Target.position;
                Attacked?.Invoke(transform.position);
                _context.Victim.ReceiveDamage(new DamageInfo(_data.Damage, false, point, toTarget.normalized));
            }

            _lastPhase = phase;
        }

        private Vector3 Walk(float deltaTime)
        {
            var position = transform.position;
            var neighbours = _sensor.Gather(position, _body);
            var target = _status.HasLure ? _status.LurePoint : _context.Target.position;
            var goal = position + _flow.Heading(position, target);
            var desired = _steering.Compute(position, goal, neighbours, _speed * _status.SpeedScale);
            var velocity = _locomotion.Advance(deltaTime, desired);
            transform.position = position + (velocity * deltaTime);
            return velocity;
        }

        private void OnDamaged(DamageInfo info)
        {
            Damaged?.Invoke(info);
            _flash.Start();
            _animator.Play(_hitId, 0, 0f);
            _pose.Punch(info.IsCrit);
            var direction = info.Direction;
            direction.y = 0f;
            _locomotion.Hit(direction);
        }

        private void OnDied()
        {
            _isDead = true;
            _body.enabled = false;
            _flash.Clear();
            _animator.Play(_deathId, 0, 0f);
            _pose.Launch(transform.InverseTransformDirection(_locomotion.Kick));
            Died?.Invoke(transform.position);
        }
    }
}

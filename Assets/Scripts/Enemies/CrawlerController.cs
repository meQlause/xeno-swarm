using System;
using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerController : MonoBehaviour
    {
        private const float MinHeadingSqr = 0.0001f;
        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int _attackId = Animator.StringToHash("Attack");
        private static readonly int _hitId = Animator.StringToHash("Hit");
        private static readonly int _deathId = Animator.StringToHash("Death");

        [SerializeField]
        private HealthComponent _healthComponent;

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private Collider _body;

        [SerializeField]
        private Renderer _renderer;

        private EnemyData _data;
        private CrawlerContext _context;
        private Action<CrawlerController> _release;
        private CrawlerSteering _steering;
        private CrawlerAttack _attack;
        private ObstacleAvoidance _avoidance;
        private MaterialPropertyBlock _flashBlock;
        private Collider[] _hits;
        private Vector3[] _neighbours;
        private Vector3 _kick;
        private AttackPhase _lastPhase;
        private float _speed;
        private float _flashRemaining;
        private float _corpseRemaining;
        private bool _isDead;

        public event Action<DamageInfo> Damaged;

        public event Action<Vector3> Died;

        public event Action<Vector3> Attacked;

        public void Initialize(EnemyData data, CrawlerContext context, Action<CrawlerController> release)
        {
            _data = data;
            _context = context;
            _release = release;
            _steering = new CrawlerSteering(data.SeparationRadius, data.SeparationWeight);
            _attack = new CrawlerAttack(data.WindUpSeconds, data.CooldownSeconds);
            _avoidance = new ObstacleAvoidance(data.ToProbe());
            _hits = new Collider[data.NeighbourCapacity];
            _neighbours = new Vector3[data.NeighbourCapacity];
            _flashBlock = new MaterialPropertyBlock();
            _flashBlock.SetColor(_baseColorId, data.FlashColor);
            _healthComponent.Health.Damaged += OnDamaged;
            _healthComponent.Health.Died += OnDied;
        }

        public void Activate(Vector3 position, int hp, float speed)
        {
            transform.position = new Vector3(position.x, _data.GroundHeight, position.z);
            _speed = speed;
            _isDead = false;
            _corpseRemaining = _data.CorpseSeconds;
            _kick = Vector3.zero;
            _lastPhase = AttackPhase.Chase;
            _flashRemaining = 0f;
            _renderer.SetPropertyBlock(null);
            _attack.Reset();
            _body.enabled = true;
            _healthComponent.ResetHealth(hp);
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (_isDead)
            {
                TickCorpse(deltaTime);
                return;
            }

            TickFlash(deltaTime);
            var toTarget = _context.Target.position - transform.position;
            toTarget.y = 0f;
            var isInRange = toTarget.sqrMagnitude <= _data.AttackRange * _data.AttackRange;
            var phase = _attack.Tick(deltaTime, isInRange);
            React(phase, toTarget);
            var heading = isInRange || phase == AttackPhase.WindUp ? toTarget : Walk(deltaTime);
            ApplyKick(deltaTime);
            Turn(heading, deltaTime);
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
            var count = Physics.OverlapSphereNonAlloc(position, _data.SeparationRadius, _hits, _data.NeighbourMask);
            var neighbourCount = 0;
            for (var index = 0; index < count; index++)
            {
                if (_hits[index] != _body)
                {
                    _neighbours[neighbourCount++] = _hits[index].transform.position;
                }
            }

            var neighbours = new ReadOnlySpan<Vector3>(_neighbours, 0, neighbourCount);
            var velocity = _steering.Compute(position, _context.Target.position, neighbours, _speed);
            velocity = _avoidance.Apply(position, velocity);
            transform.position = position + (velocity * deltaTime);
            return velocity;
        }

        private void Turn(Vector3 heading, float deltaTime)
        {
            if (heading.sqrMagnitude < MinHeadingSqr)
            {
                return;
            }

            var goal = Quaternion.LookRotation(heading);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, _data.TurnSpeed * deltaTime);
        }

        private void ApplyKick(float deltaTime)
        {
            var step = Vector3.ClampMagnitude(_kick, _data.Knockback * deltaTime / _data.HitFlashSeconds);
            transform.position += step;
            _kick -= step;
        }

        private void TickFlash(float deltaTime)
        {
            if (_flashRemaining <= 0f)
            {
                return;
            }

            _flashRemaining -= deltaTime;
            if (_flashRemaining <= 0f)
            {
                _renderer.SetPropertyBlock(null);
            }
        }

        private void TickCorpse(float deltaTime)
        {
            _corpseRemaining -= deltaTime;
            if (_corpseRemaining <= 0f)
            {
                _release(this);
            }
        }

        private void OnDamaged(DamageInfo info)
        {
            Damaged?.Invoke(info);
            _flashRemaining = _data.HitFlashSeconds;
            _renderer.SetPropertyBlock(_flashBlock);
            _animator.Play(_hitId, 0, 0f);
            var direction = info.Direction;
            direction.y = 0f;
            _kick = direction.normalized * _data.Knockback;
        }

        private void OnDied()
        {
            _isDead = true;
            _body.enabled = false;
            _renderer.SetPropertyBlock(null);
            _animator.Play(_deathId, 0, 0f);
            _context.DeathEffects.Play(transform.position, Quaternion.identity);
            _context.Gibs.Play(transform.position, Quaternion.identity);
            Died?.Invoke(transform.position);
        }
    }
}

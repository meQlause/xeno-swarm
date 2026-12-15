using System;
using ALS.Combat;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    public class BossController : MonoBehaviour
    {
        private static readonly int _deathId = Animator.StringToHash("Death");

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
        private Transform _muzzle;

        [SerializeField]
        private Transform _warningRing;

        [SerializeField]
        private AcidGlob _globPrefab;

        private BossData _data;
        private BossContext _context;
        private BossBrain _brain;
        private AcidSpitter _spitter;
        private FlowLayer _flow;
        private HitFlash _flash;
        private BossPose _pose;
        private ArmatureRig _rig;
        private BossClips _clips;
        private BossAppearance _appearance;
        private float _corpseRemaining;
        private bool _isDead;

        public event Action<DamageInfo> Damaged;
        public event Action<Vector3> Summoned;
        public event Action Stomped;
        public event Action<Vector3> Spat;
        public event Action<Vector3> Died;

        public Health Health => _healthComponent.Health;
        public BossAttack Attack => _brain.CurrentAttack;
        public bool IsAlive => gameObject.activeInHierarchy && !_isDead;
        internal AcidGlob Projectile => _globPrefab;

        public void SetAppearance(GameObject model, RuntimeAnimatorController controller, ISpawner spawner)
        {
            _appearance ??= new BossAppearance(_armature, _renderer, _animator);
            var appearance = _appearance.Show(model, controller, spawner);
            _renderer = appearance.Body;
            _animator = appearance.Animator ?? _animator;
            _clips?.SetAnimator(_animator);
            _flash?.SetRenderers(appearance.Renderers);
        }

        public void Initialize(BossData data, BossContext context, FlowLayer flow, ISpawner spawner)
        {
            _data = data;
            _context = context;
            _flow = flow;
            _spitter = new AcidSpitter(data.Spit, context, _globPrefab, spawner);
            _flash = new HitFlash(_renderer, data.FlashColor, data.HitFlashSeconds);
            _rig = new ArmatureRig(_armature);
            _clips = new BossClips(_animator);
            var diameter = data.Stomp.Radius * 2f;
            _warningRing.localScale = new Vector3(diameter, 1f, diameter);
            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
        }

        public void Activate(Vector3 position, int hp)
        {
            transform.position = position;
            gameObject.SetActive(true);
            _isDead = false;
            _corpseRemaining = _data.CorpseSeconds;
            _pose = new BossPose(_data.Feel);
            _flash.Clear();
            _warningRing.gameObject.SetActive(false);
            _body.enabled = true;
            CreateBrain();
            _healthComponent.ResetHealth(hp);
        }

        public void EnterGhostMode()
        {
            _body.enabled = false;
            enabled = false;
        }

        internal void ShowGhost(float deltaTime, BossAttack attack)
        {
            _clips.Follow(attack);
            StepPose(deltaTime, attack);
        }

        private void CreateBrain()
        {
            _brain = new BossBrain(_data.ToSettings());
            _brain.StompTelegraphed += ShowWarning;
            _brain.Stomped += Stomp;
            _brain.Spat += Spit;
            _brain.Spawned += () => Summoned?.Invoke(transform.position);
            _clips.Restart(_brain.CurrentAttack);
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (_isDead)
            {
                _corpseRemaining -= deltaTime;
                gameObject.SetActive(_corpseRemaining > 0f);
                return;
            }

            _flash.Tick(deltaTime);
            if (!_context.Targets.TryGetNearest(transform.position, out var target))
            {
                return;
            }

            var toTarget = Vector3.ProjectOnPlane(target.Position - transform.position, Vector3.up);
            _brain.Tick(deltaTime, toTarget.magnitude);
            _clips.Follow(_brain.CurrentAttack);
            if (_brain.IsMoving && toTarget.magnitude > _data.StopDistance)
            {
                var heading = _flow.Heading(transform.position, target.Position);
                transform.position += heading * (_data.Speed * deltaTime);
            }

            HeadingTurn.Apply(transform, toTarget, _data.TurnSpeed * deltaTime);
        }

        private void LateUpdate() => StepPose(Time.deltaTime, _brain.CurrentAttack);

        private void StepPose(float deltaTime, BossAttack attack)
        {
            _pose.Step(deltaTime, attack);
            _rig.Apply(Vector3.up * _pose.Lift, Vector3.right * _pose.Pitch, 1f);
        }

        private void ShowWarning() => _warningRing.gameObject.SetActive(true);

        private void Stomp()
        {
            _pose.Slam();
            _warningRing.gameObject.SetActive(false);
            _context.Effects.Stomp.Play(transform.position, Quaternion.identity);
            Stomped?.Invoke();
            _context.StompAt(transform.position, _data.Stomp);
        }

        private void Spit()
        {
            Spat?.Invoke(_muzzle.position);
            if (_context.TryAimFrom(_muzzle.position, out var aim))
            {
                _spitter.Fire(_muzzle.position, aim);
            }
        }

        private void OnDamaged(DamageInfo info)
        {
            Damaged?.Invoke(info);
            _flash.Start();
        }

        private void OnDied()
        {
            _isDead = true;
            _brain.Stop();
            _body.enabled = false;
            _warningRing.gameObject.SetActive(false);
            _flash.Clear();
            _animator.Play(_deathId, 0, 0f);
            _context.Effects.Death.Play(transform.position, Quaternion.identity);
            _context.Effects.Gibs.Play(transform.position, Quaternion.identity);
            Died?.Invoke(transform.position);
        }
    }
}

using System;
using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    public class BossController : MonoBehaviour
    {
        private static readonly int _deathId = Animator.StringToHash("Death");
        private readonly Dictionary<BossData, BossMind> _minds = new Dictionary<BossData, BossMind>();
        private readonly BossSignals _signals = new BossSignals();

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
        private BossRig _rig;
        private BossMind _mind;
        private ISpawner _spawner;
        private HitFlash _flash;
        private BossPose _pose;
        private ArmatureRig _armatureRig;
        private BossClips _clips;
        private BossAppearance _appearance;
        private float _corpseRemaining;
        private bool _isDead;

        public event Action<DamageInfo> Damaged;
        public event Action<Vector3> Died;

        public BossSignals Signals => _signals;
        public Health Health => _healthComponent.Health;
        public BossAttack Attack => _mind.Attack;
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
            _spawner = spawner;
            _rig = new BossRig(transform, _muzzle, _warningRing, _signals) { Context = context, Flow = flow };
            _flash = new HitFlash(_renderer, data.FlashColor, data.HitFlashSeconds);
            _armatureRig = new ArmatureRig(_armature);
            _clips = new BossClips(_animator);
            _signals.Stomped += () => _pose.Slam();
            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
        }

        public void Activate(BossData data, Vector3 position, int hp)
        {
            _data = data;
            transform.position = position;
            gameObject.SetActive(true);
            _isDead = false;
            _corpseRemaining = data.CorpseSeconds;
            _pose = new BossPose(data.Feel);
            _flash.Clear();
            _warningRing.gameObject.SetActive(false);
            _body.enabled = true;
            _mind?.Stop();
            _mind = MindFor(data);
            _mind.Begin();
            _clips.Restart(_mind.Attack);
            Health.SetGuard(_mind.Guard);
            _healthComponent.ResetHealth(hp);
        }

        public void Dismiss()
        {
            _mind.Stop();
            gameObject.SetActive(false);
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

        private BossMind MindFor(BossData data)
        {
            if (!_minds.TryGetValue(data, out var mind))
            {
                var spitter = new AcidSpitter(data.Spit, _rig.Context, _globPrefab, _spawner);
                mind = data.HasPattern
                    ? new PatternMind(_rig, data.Pattern, spitter)
                    : new TitanMind(_rig, data, spitter);
                _minds.Add(data, mind);
            }

            return mind;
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
            if (_rig.Context.Targets.TryGetNearest(transform.position, out var target))
            {
                Hunt(target.Position, deltaTime);
            }
        }

        private void Hunt(Vector3 target, float deltaTime)
        {
            _mind.Tick(deltaTime, target, Health.Current / (float)Health.Max);
            _clips.Follow(_mind.Attack);
            var toTarget = Vector3.ProjectOnPlane(target - transform.position, Vector3.up);
            if (_mind.IsMoving && toTarget.magnitude > _data.StopDistance)
            {
                var heading = _rig.Flow.Heading(transform.position, target);
                transform.position += heading * (_data.Speed * _mind.SpeedScale * deltaTime);
            }

            if (_mind.CanTurn)
            {
                HeadingTurn.Apply(transform, toTarget, _data.TurnSpeed * deltaTime);
            }
        }

        private void LateUpdate() => StepPose(Time.deltaTime, _mind.Attack);

        private void StepPose(float deltaTime, BossAttack attack)
        {
            _pose.Step(deltaTime, attack);
            _armatureRig.Apply(Vector3.up * _pose.Lift, Vector3.right * _pose.Pitch, 1f);
        }

        private void OnDamaged(DamageInfo info)
        {
            Damaged?.Invoke(info);
            _flash.Start();
        }

        private void OnDied()
        {
            _isDead = true;
            _mind.Stop();
            _body.enabled = false;
            _warningRing.gameObject.SetActive(false);
            _flash.Clear();
            _animator.Play(_deathId, 0, 0f);
            _rig.Context.Effects.Death.Play(transform.position, Quaternion.identity);
            _rig.Context.Effects.Gibs.Play(transform.position, Quaternion.identity);
            Died?.Invoke(transform.position);
        }
    }
}

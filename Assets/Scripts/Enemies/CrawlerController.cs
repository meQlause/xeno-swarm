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
        private CrawlerActor _actor;
        private CrawlerMotor _motor;
        private CrawlerVisuals _visuals;
        private CrawlerStatus _status;
        private CrawlerCorpse _corpse;
        private AlienShow _show;
        private AlienForm _form;
        private float _speed;
        private bool _isDead;

        public event Action<DamageInfo> Damaged;
        public event Action<Vector3> Died;
        public event Action<Vector3, DamageKind, bool> DiedWithKind;
        public bool IsFrozen => _status.IsFrozen;
        public bool IsWet => _status.IsWet;
        public bool IsOiled => _status.IsOiled;
        public DamageKind LastDamageKind => _status.LastDamageKind;
        public int EnemyId { get; set; }
        public StoryEnemyKind Kind => _actor.Kind;
        public GhostState GhostState => GhostRules.StateOf(_isDead, _form != AlienForm.Plain, _show.PhaseSeen);
        internal CrawlerVisuals Visuals => _visuals;
        internal AlienShow Show => _show;

        public void Initialize(
            EnemyData data,
            CrawlerContext context,
            FlowLayer flow,
            Action<CrawlerController> release
        )
        {
            _data = data;
            _context = context;
            _release = release;
            _motor = new CrawlerMotor(data, flow, _body, transform);
            _visuals = new CrawlerVisuals(_animator, _renderer, _armature, data);
            var mind = new AlienMind(data.Aliens, context.World, transform);
            _actor = new CrawlerActor(new CrawlerCombat(data, context, _visuals), _motor, mind, transform);
            _status = new CrawlerStatus();
            _show = new AlienShow(data.Aliens, context.World.Stage);
            _corpse = new CrawlerCorpse(_visuals.Pose, context.Effects, data.CorpseSeconds);
            _healthComponent.Health.SetGuard(mind);
            _healthComponent.Health.Damaged += OnDamaged;
            _healthComponent.Health.Died += OnDied;
        }

        public void SetStoryRole(StoryEnemyKind kind, GameObject model, ISpawner spawner)
        {
            _actor.Become(kind);
            _show.Become(kind);
            _visuals.ShowModel(kind, model, spawner);
            _visuals.WindUpRate = _show.ClipRate(_data.Aliens.WindUpOf(kind, _data.WindUpSeconds));
            ShowForm(AlienForm.Plain);
        }

        public void Activate(Vector3 position, int hp, float speed, CrawlerVariation variation)
        {
            _speed = speed * variation.Speed;
            _actor.Place(position, _speed);
            _isDead = false;
            _status.Reset();
            _corpse.Begin();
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
            _motor.Push(impulse.Push);
        }

        public void Lure(Vector3 point, float seconds) => _status.Lure(point, seconds);

        public void ApplyElement(DamageKind kind, float intensity)
        {
            _status.ApplyElement(kind, intensity);
            _healthComponent.Health.SetVulnerability(_status.DamageTakenMultiplier);
        }

        internal void ShowForm(AlienForm form)
        {
            _form = form;
            _visuals.SetForm(form);
            if (_contactShadow != null)
            {
                _contactShadow.SetActive(ContactShadowRules.ShowsContactShadow(Kind) && form != AlienForm.Buried);
            }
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
                Act(deltaTime, target);
            }
        }

        private void Act(float deltaTime, PlayerTarget target)
        {
            var hasStruck = _actor.Act(deltaTime, target, _status);
            _body.enabled = _actor.Intent.Form != AlienForm.Buried;
            ShowForm(_actor.Intent.Form);
            _show.Follow(deltaTime, _actor.Phase, transform);
            if (hasStruck)
            {
                _show.Strike(transform);
                BurstAfterStrike();
            }
        }

        private void BurstAfterStrike()
        {
            if (Kind == StoryEnemyKind.Sporeling)
            {
                var hp = _healthComponent.Health.Current;
                _healthComponent.Health.Damage(new DamageInfo(hp, false, transform.position, Vector3.zero));
            }
        }

        private void LateUpdate() => _visuals.StepPose(Time.deltaTime, _motor.YawRate, _actor.Phase);

        private void OnDamaged(DamageInfo info)
        {
            _status.RecordHit(info, _data.Damage * HeavyBlastMultiplier);
            Damaged?.Invoke(info);
            _visuals.PlayHit(info.IsCrit);
            _actor.Struck(info.Direction);
        }

        private void OnDied()
        {
            _isDead = true;
            _body.enabled = false;
            _visuals.PlayDeath(_motor.LocalKick);
            Died?.Invoke(transform.position);
            DiedWithKind?.Invoke(transform.position, _status.LastDamageKind, _status.IsHeavyBlast);
        }
    }
}

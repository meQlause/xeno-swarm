using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerVisuals
    {
        private static readonly int _attackId = Animator.StringToHash("Attack");
        private static readonly int _hitId = Animator.StringToHash("Hit");
        private static readonly int _deathId = Animator.StringToHash("Death");
        private static readonly int _walkId = Animator.StringToHash("Walk");

        private readonly CrawlerFeelData _feel;
        private readonly CrawlerPose _pose;
        private readonly HitFlash _flash;
        private readonly ArmatureRig _rig;
        private readonly CrawlerSkins _skins;
        private readonly AlienPresenter _alien;
        private Animator _activeAnimator;
        private float _bodyScale;
        private AttackPhase _phase;

        public CrawlerVisuals(Animator animator, Renderer renderer, Transform armature, EnemyData data)
        {
            _activeAnimator = animator;
            _feel = data.Feel;
            _pose = new CrawlerPose(data.Feel, data.WindUpSeconds);
            _flash = new HitFlash(renderer, data.FlashColor, data.HitFlashSeconds);
            _rig = new ArmatureRig(armature);
            _skins = new CrawlerSkins(armature, animator, renderer);
            _alien = new AlienPresenter(data.Aliens);
        }

        public CrawlerPose Pose => _pose;

        internal float WindUpRate { get; set; } = 1f;

        public void ShowModel(StoryEnemyKind kind, GameObject model, ISpawner spawner)
        {
            var active = _skins.Show(kind, model, spawner);
            _activeAnimator = active.Animator;
            _flash.SetRenderers(active.Renderers);
            _alien.SetForm(AlienForm.Plain);
            _alien.SetRenderers(active.Renderers);
        }

        public void Begin(float speed, CrawlerVariation variation)
        {
            _bodyScale = variation.Scale;
            _flash.Clear();
            _pose.Begin();
            _alien.Begin();
            SetSpeed(speed / _feel.ClipSpeed);
            PlayState(_walkId, variation.CycleOffset);
        }

        public void Tick(float deltaTime, float effectiveSpeed, bool isStopped)
        {
            _flash.Tick(deltaTime);
            SetSpeed(isStopped ? 0f : ClipRate(effectiveSpeed));
        }

        public void StepPose(float deltaTime, float yawRate, AttackPhase phase)
        {
            _phase = phase;
            _pose.Step(deltaTime, yawRate, phase);
            _alien.Step(deltaTime);
            if (_pose.NeedsApply || _alien.IsShifting)
            {
                var euler = new Vector3(_pose.SpinDegrees, 0f, _pose.RollDegrees);
                _rig.Apply(_pose.Offset + _alien.Offset, euler, _bodyScale * _pose.Scale.x);
            }
        }

        public void PlayAttack() => PlayState(_attackId, 0f);

        public void PlayHit(bool isCrit)
        {
            _flash.Start();
            PlayState(_hitId, 0f);
            _pose.Punch(isCrit);
        }

        public void PlayDeath(Vector3 localKick)
        {
            _flash.Clear();
            PlayState(_deathId, 0f);
            _pose.Launch(localKick);
        }

        internal void SetForm(AlienForm form) => _alien.SetForm(form);

        internal void Cue(AlienCue cue)
        {
            if (!_alien.TryChange(cue) || _activeAnimator == null)
            {
                return;
            }

            var stateId = cue == AlienCue.None ? _walkId : AlienPresenter.StateOf(cue);
            if (_activeAnimator.HasState(0, stateId))
            {
                PlayState(stateId, 0f);
            }
        }

        private float ClipRate(float effectiveSpeed)
        {
            return _phase switch
            {
                AttackPhase.Chase => effectiveSpeed / _feel.ClipSpeed,
                AttackPhase.WindUp => WindUpRate,
                _ => 1f,
            };
        }

        private void SetSpeed(float speed)
        {
            if (_activeAnimator != null)
            {
                _activeAnimator.speed = speed;
            }
        }

        private void PlayState(int stateId, float normalizedTime)
        {
            if (_activeAnimator != null)
            {
                _activeAnimator.Play(stateId, 0, normalizedTime);
            }
        }
    }
}

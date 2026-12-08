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

        private readonly Animator _animator;
        private readonly CrawlerFeelData _feel;
        private readonly CrawlerPose _pose;
        private readonly HitFlash _flash;
        private readonly ArmatureRig _rig;
        private float _bodyScale;

        public CrawlerVisuals(Animator animator, Renderer renderer, Transform armature, EnemyData data)
        {
            _animator = animator;
            _feel = data.Feel;
            _pose = new CrawlerPose(data.Feel, data.WindUpSeconds);
            _flash = new HitFlash(renderer, data.FlashColor, data.HitFlashSeconds);
            _rig = new ArmatureRig(armature);
        }

        public CrawlerPose Pose => _pose;

        public void Begin(float speed, CrawlerVariation variation)
        {
            _bodyScale = variation.Scale;
            _flash.Clear();
            _pose.Begin();
            _animator.speed = speed / _feel.ClipSpeed;
            _animator.Play(_walkId, 0, variation.CycleOffset);
        }

        public void Tick(float deltaTime, float effectiveSpeed, bool isStopped)
        {
            _flash.Tick(deltaTime);
            _animator.speed = isStopped ? 0f : effectiveSpeed / _feel.ClipSpeed;
        }

        public void StepPose(float deltaTime, float yawRate, AttackPhase phase)
        {
            _pose.Step(deltaTime, yawRate, phase);
            if (_pose.NeedsApply)
            {
                var euler = new Vector3(_pose.SpinDegrees, 0f, _pose.RollDegrees);
                _rig.Apply(_pose.Offset, euler, _bodyScale * _pose.Scale.x);
            }
        }

        public void PlayAttack()
        {
            _animator.Play(_attackId, 0, 0f);
        }

        public void PlayHit(bool isCrit)
        {
            _flash.Start();
            _animator.Play(_hitId, 0, 0f);
            _pose.Punch(isCrit);
        }

        public void PlayDeath(Vector3 localKick)
        {
            _flash.Clear();
            _animator.Play(_deathId, 0, 0f);
            _pose.Launch(localKick);
        }
    }
}

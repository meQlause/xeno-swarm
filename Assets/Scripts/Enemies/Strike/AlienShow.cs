using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class AlienShow
    {
        private const float StrikeEchoSeconds = 0.15f;

        private readonly AlienTuning _tuning;
        private readonly StrikeStage _stage;
        private StrikeLook _look;
        private AttackPhase _phase;
        private float _echoLeft;

        internal AlienShow(AlienTuning tuning, StrikeStage stage)
        {
            _tuning = tuning;
            _stage = stage;
        }

        internal bool StrikesOnLanding => _look != null && _look.Wake != null;

        internal AttackPhase PhaseSeen => _echoLeft > 0f ? AttackPhase.Strike : _phase;

        internal void Become(StoryEnemyKind kind)
        {
            _look = _tuning.StrikeOf(kind);
            _phase = AttackPhase.Chase;
            _echoLeft = 0f;
        }

        internal float ClipRate(float windUpSeconds) => _look != null ? _look.ClipRate(windUpSeconds) : 1f;

        internal void Follow(float deltaTime, AttackPhase phase, Transform body)
        {
            var hasChanged = phase != _phase;
            _phase = phase;
            _echoLeft -= deltaTime;
            if (_look == null)
            {
                return;
            }

            if (phase == AttackPhase.WindUp)
            {
                WindUp(deltaTime, hasChanged, _look.GatherPose(body));
            }
            else if (phase == AttackPhase.Strike)
            {
                _stage.Flow(_look.Wake, _look.GatherPose(body), deltaTime);
            }
        }

        internal void Strike(Transform body)
        {
            _echoLeft = StrikeEchoSeconds;
            if (_look == null)
            {
                return;
            }

            var pose = _look.StrikePose(body);
            _stage.Burst(_look.Strike, pose.position, pose.rotation);
            _stage.Sound(_look.StrikeSound, pose.position);
        }

        private void WindUp(float deltaTime, bool isStart, Pose pose)
        {
            if (isStart)
            {
                _stage.Burst(_look.Gather, pose.position, pose.rotation);
                _stage.Sound(_look.WindUpSound, pose.position);
            }

            _stage.Flow(_look.Gather, pose, deltaTime);
        }
    }
}

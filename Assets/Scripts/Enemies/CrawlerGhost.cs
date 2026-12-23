using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class CrawlerGhost
    {
        private readonly CrawlerController _crawler;
        private readonly GhostContext _context;
        private readonly IRandomSource _random = new UnityRandomSource();
        private readonly CrawlerVisuals _visuals;
        private readonly CrawlerCorpse _corpse;
        private GhostState _state;
        private Vector3 _target;
        private float _targetYaw;
        private float _yaw;
        private float _yawRate;
        private float _speed;

        internal CrawlerGhost(CrawlerController crawler, CrawlerEffects effects, GhostContext context)
        {
            _crawler = crawler;
            _context = context;
            _visuals = crawler.Visuals;
            _corpse = new CrawlerCorpse(_visuals.Pose, effects, context.Data.CorpseSeconds);
        }

        internal CrawlerController Crawler => _crawler;

        internal int Key { get; private set; }

        internal float LastSeen { get; private set; }

        internal Vector3 Position => _crawler.transform.position;

        internal void PlayHit(bool isCrit)
        {
            if (_state != GhostState.Dying)
            {
                _visuals.PlayHit(isCrit);
            }
        }

        internal bool IsRespawnedBy(GhostFrame frame)
        {
            return _state == GhostState.Dying && frame.Tag.State != GhostState.Dying;
        }

        internal void Show(GhostFrame frame, GameObject model, float now)
        {
            Key = frame.Key;
            _state = GhostState.Moving;
            _speed = 0f;
            _yaw = frame.YawDegrees;
            _crawler.SetStoryRole((StoryEnemyKind)frame.Tag.Variant, model, _context.Spawner);
            _crawler.ActivateGhost(frame.Position, CrawlerVariation.Roll(_random, _context.Data.Feel));
            _crawler.transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            _corpse.Begin();
            Receive(frame, now);
        }

        internal void Receive(GhostFrame frame, float now)
        {
            LastSeen = now;
            _target = frame.Position;
            _targetYaw = frame.YawDegrees;
            if (frame.Tag.State == _state)
            {
                return;
            }

            _state = frame.Tag.State;
            var form = GhostRules.FormOf(_state, _crawler.Kind);
            _crawler.ShowForm(form);
            _visuals.Cue(GhostRules.CueOf(form));
            if (_state == GhostState.Attacking)
            {
                _visuals.PlayAttack();
            }
            else if (_state == GhostState.Dying)
            {
                _visuals.PlayDeath(Vector3.back);
                _context.World.LeaveRemains(_crawler.Kind, Position, false);
            }
        }

        internal void Step(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            var body = _crawler.transform;
            var blend = GhostRules.Blend(_context.Settings.FollowRate, deltaTime);
            var before = body.position;
            var next = GhostRules.Follow(before, _target, blend, _context.Settings.TeleportDistance);
            body.position = _context.Flow.Grounded(next, _context.Data.GroundHeight);
            var yaw = GhostRules.FollowYaw(_yaw, _targetYaw, blend);
            _yawRate = Mathf.DeltaAngle(_yaw, yaw) / deltaTime;
            _yaw = yaw;
            body.rotation = Quaternion.Euler(0f, yaw, 0f);
            var flat = new Vector3(next.x - before.x, 0f, next.z - before.z);
            _speed = Mathf.Lerp(_speed, flat.magnitude / deltaTime, blend);
            Animate(deltaTime, body);
        }

        private void Animate(float deltaTime, Transform body)
        {
            _visuals.Tick(deltaTime, _speed, _state == GhostState.Attacking);
            _visuals.StepPose(deltaTime, _yawRate, GhostRules.PhaseOf(_state));
            if (_state == GhostState.Dying)
            {
                _corpse.Tick(deltaTime, body);
            }
        }
    }
}

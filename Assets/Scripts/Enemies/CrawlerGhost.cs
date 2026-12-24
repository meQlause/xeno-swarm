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

        internal bool IsInSight => GhostRules.IsInSight(_state);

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

            var before = _state;
            _state = frame.Tag.State;
            var form = GhostRules.FormOf(_state, _crawler.Kind);
            _crawler.ShowForm(form);
            _visuals.Cue(IsLunging(_state) ? AlienCue.Lunge : GhostRules.CueOf(form));
            ShowStrike(before);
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

        private bool IsLunging(GhostState state) => state == GhostState.Striking && _crawler.Show.StrikesOnLanding;

        private void ShowStrike(GhostState before)
        {
            var isDirect = _state == GhostState.Striking && !_crawler.Show.StrikesOnLanding;
            var isLanding = IsLunging(before) && _state != GhostState.Dying;
            var isSpore = before == GhostState.Attacking && _state == GhostState.Dying;
            if (isDirect || isLanding || (isSpore && _crawler.Kind == StoryEnemyKind.Sporeling))
            {
                _crawler.Show.Strike(_crawler.transform);
            }

            if (isDirect && _crawler.Kind == StoryEnemyKind.Spitter)
            {
                _context.FireAcid(Position + Vector3.up, _crawler.transform.forward);
            }
        }

        private void Animate(float deltaTime, Transform body)
        {
            var phase = GhostRules.PhaseOf(_state);
            _visuals.Tick(deltaTime, _speed, false);
            _visuals.StepPose(deltaTime, _yawRate, phase);
            _crawler.Show.Follow(deltaTime, phase, body);
            if (_state == GhostState.Dying)
            {
                _corpse.Tick(deltaTime, body);
            }
        }
    }
}

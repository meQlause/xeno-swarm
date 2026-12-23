using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class CrawlerActor
    {
        private readonly CrawlerCombat _combat;
        private readonly CrawlerMotor _motor;
        private readonly AlienMind _mind;
        private readonly Transform _body;
        private float _speed;

        internal CrawlerActor(CrawlerCombat combat, CrawlerMotor motor, AlienMind mind, Transform body)
        {
            _combat = combat;
            _motor = motor;
            _mind = mind;
            _body = body;
        }

        internal StoryEnemyKind Kind => _combat.Kind;

        internal AttackPhase Phase => _combat.Phase;

        internal AlienIntent Intent { get; private set; }

        internal void Become(StoryEnemyKind kind)
        {
            _combat.Reset(kind);
            _mind.Become(kind);
            Intent = AlienIntent.Wait;
        }

        internal void Place(Vector3 position, float speed)
        {
            _speed = speed;
            _motor.Place(position);
        }

        internal void Struck(Vector3 direction)
        {
            _mind.Alarm();
            _motor.Hit(direction);
        }

        internal bool Act(float deltaTime, PlayerTarget target, CrawlerStatus status)
        {
            var toTarget = target.Position - _body.position;
            toTarget.y = 0f;
            Intent = _mind.Think(new AlienSense(deltaTime, _body, toTarget), status.IsStopped);
            var canStrike = Intent.Strike == AlienStrike.Standard;
            var isInRange = canStrike && _combat.InRange(status.IsStopped, toTarget, _body.position, target);
            var hasStruck = _combat.Advance(deltaTime, Intent, isInRange);
            if (hasStruck)
            {
                _combat.Strike(_body.position, toTarget, target);
            }

            var isHolding = isInRange || _combat.Phase == AttackPhase.WindUp;
            var goal = status.HasLure ? status.LurePoint : target.Position;
            var course = isHolding ? AlienIntent.Wait : Intent.Toward(goal);
            _motor.Step(deltaTime, new MotorOrder(course, toTarget, _speed * status.SpeedScale, _mind.TurnScale));
            return hasStruck;
        }
    }
}

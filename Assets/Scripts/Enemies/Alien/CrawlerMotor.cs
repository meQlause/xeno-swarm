using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class CrawlerMotor
    {
        private const float ProbeDistance = 1f;
        private const float MinSpeedSqr = 0.01f;
        private const float RetreatFanDegrees = 45f;
        private const int RetreatFanSteps = 2;

        private readonly EnemyData _data;
        private readonly FlowLayer _flow;
        private readonly Transform _body;
        private readonly Collider _collider;
        private readonly CrawlerSteering _steering;
        private readonly CrawlerLocomotion _locomotion;
        private readonly NeighbourSensor _sensor;

        internal CrawlerMotor(EnemyData data, FlowLayer flow, Collider collider, Transform body)
        {
            _data = data;
            _flow = flow;
            _collider = collider;
            _body = body;
            _steering = new CrawlerSteering(data.SeparationRadius, data.SeparationWeight);
            _locomotion = new CrawlerLocomotion(data.Feel, data.TurnSpeed, data.Knockback, data.HitFlashSeconds);
            _sensor = new NeighbourSensor(data.SeparationRadius, data.NeighbourMask, data.NeighbourCapacity);
        }

        internal float YawRate { get; private set; }

        internal Vector3 LocalKick => _body.InverseTransformDirection(_locomotion.Kick);

        internal void Place(Vector3 position)
        {
            _body.position = _flow.Grounded(position, _data.GroundHeight);
            _locomotion.Reset();
            YawRate = 0f;
        }

        internal void Hit(Vector3 direction)
        {
            direction.y = 0f;
            _locomotion.Hit(direction);
        }

        internal void Push(Vector3 displacement) => _locomotion.Push(displacement);

        internal void Step(float deltaTime, MotorOrder order)
        {
            var heading = Move(deltaTime, order);
            _body.position = _flow.Grounded(_body.position + _locomotion.KickStep(deltaTime), _data.GroundHeight);
            YawRate = _locomotion.Turn(_body, heading, deltaTime, order.TurnScale);
        }

        private Vector3 Move(float deltaTime, MotorOrder order)
        {
            var position = _body.position;
            switch (order.Move)
            {
                case AlienMove.Hold:
                    return _locomotion.Hold(order.ToTarget);
                case AlienMove.Dash:
                    return Dash(order.Point, deltaTime);
                case AlienMove.Retreat:
                    Walk(deltaTime, Away(position, order.ToTarget), order.Speed);
                    return order.ToTarget;
                case AlienMove.GoTo:
                    return Walk(deltaTime, Toward(position, order.Point), order.Speed);
                default:
                    var course = _flow.Heading(position, order.Point);
                    return Walk(deltaTime, course, order.Speed * Alignment(course, order.TurnScale));
            }
        }

        private Vector3 Walk(float deltaTime, Vector3 course, float speed)
        {
            var position = _body.position;
            var neighbours = _sensor.Gather(position, _collider);
            var desired = _steering.Compute(position, position + course, neighbours, speed);
            var velocity = _locomotion.Advance(deltaTime, desired);
            _body.position = position + (velocity * deltaTime);
            return velocity.sqrMagnitude < MinSpeedSqr ? course : velocity;
        }

        private Vector3 Dash(Vector3 velocity, float deltaTime)
        {
            var next = _body.position + (velocity * deltaTime);
            if (_flow.Grid.IsWalkableAt(next))
            {
                _body.position = next;
            }

            return _locomotion.Hold(velocity);
        }

        private Vector3 Toward(Vector3 position, Vector3 point)
        {
            var course = point - position;
            course.y = 0f;
            var isOpen = _flow.Grid.HasLineOfSight(position, point);
            return isOpen ? course.normalized : _flow.Heading(position, point);
        }

        private Vector3 Away(Vector3 position, Vector3 toTarget)
        {
            var away = -toTarget.normalized;
            for (var step = 0; step <= RetreatFanSteps * 2; step++)
            {
                var side = step % 2 == 0 ? 1f : -1f;
                var degrees = (step + 1) / 2 * RetreatFanDegrees * side;
                var course = Quaternion.AngleAxis(degrees, Vector3.up) * away;
                if (_flow.Grid.IsWalkableAt(position + (course * ProbeDistance)))
                {
                    return course;
                }
            }

            return Vector3.zero;
        }

        private float Alignment(Vector3 course, float turnScale)
        {
            return turnScale < 1f ? Mathf.Clamp01(Vector3.Dot(_body.forward, course)) : 1f;
        }
    }
}

using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct BossArea
    {
        public BossArea(BossShape shape, Vector3 origin, Vector3 heading, Vector2 size)
        {
            Shape = shape;
            Origin = origin;
            Heading = heading;
            Width = size.x;
            Reach = size.y;
        }

        public BossShape Shape { get; }

        public Vector3 Origin { get; }

        public Vector3 Heading { get; }

        public float Width { get; }

        public float Reach { get; }

        public bool Contains(Vector3 point)
        {
            var offset = Vector3.ProjectOnPlane(point - Origin, Vector3.up);
            var distance = offset.magnitude;
            return Shape switch
            {
                BossShape.Cone => distance <= Reach && Vector3.Angle(Heading, offset) <= Width * 0.5f,
                BossShape.Lanes => IsInLane(offset),
                BossShape.Dash => IsInLane(offset),
                BossShape.Ring => Mathf.Abs(distance - Reach) <= Width * 0.5f,
                _ => distance <= Reach,
            };
        }

        public BossArea WithReach(float reach) => new BossArea(Shape, Origin, Heading, new Vector2(Width, reach));

        private bool IsInLane(Vector3 offset)
        {
            var along = Vector3.Dot(offset, Heading);
            var side = (offset - (Heading * along)).magnitude;
            return along >= 0f && along <= Reach && side <= Width * 0.5f;
        }
    }
}

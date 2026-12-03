using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerAvoidance
    {
        private readonly EnemyData _data;

        public CrawlerAvoidance(EnemyData data)
        {
            _data = data;
        }

        public static Vector3 Deflect(Vector3 velocity, Vector3 normal, Vector3 slide, float closeness)
        {
            var inward = Mathf.Min(0f, Vector3.Dot(velocity, normal));
            return velocity - ((normal + slide) * inward * closeness);
        }

        public Vector3 Apply(Vector3 position, Vector3 velocity)
        {
            if (velocity.sqrMagnitude < Mathf.Epsilon || !Probe(position, velocity, out var hit))
            {
                return velocity;
            }

            var normal = hit.normal;
            normal.y = 0f;
            normal.Normalize();
            var slide = Vector3.Cross(Vector3.up, normal);
            slide *= Mathf.Sign(Vector3.Dot(slide, hit.point - hit.collider.bounds.center));
            return Deflect(velocity, normal, slide, 1f - (hit.distance / _data.LookAhead));
        }

        private bool Probe(Vector3 position, Vector3 velocity, out RaycastHit hit)
        {
            return Physics.SphereCast(
                position + (Vector3.up * _data.ProbeHeight),
                _data.ProbeRadius,
                velocity.normalized,
                out hit,
                _data.LookAhead,
                _data.ObstacleMask,
                QueryTriggerInteraction.Ignore
            );
        }
    }
}

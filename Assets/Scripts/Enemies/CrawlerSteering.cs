using System;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerSteering
    {
        private readonly float _separationRadius;
        private readonly float _separationWeight;

        public CrawlerSteering(float separationRadius, float separationWeight)
        {
            _separationRadius = separationRadius;
            _separationWeight = separationWeight;
        }

        public Vector3 Compute(Vector3 position, Vector3 goal, ReadOnlySpan<Vector3> neighbours, float speed)
        {
            var desired = Flatten(goal - position).normalized;
            for (var index = 0; index < neighbours.Length; index++)
            {
                desired += Push(position, neighbours[index]);
            }

            return Vector3.ClampMagnitude(desired, 1f) * speed;
        }

        private static Vector3 Flatten(Vector3 vector)
        {
            vector.y = 0f;
            return vector;
        }

        private Vector3 Push(Vector3 position, Vector3 neighbour)
        {
            var offset = Flatten(position - neighbour);
            var distance = offset.magnitude;
            if (distance >= _separationRadius || distance < Mathf.Epsilon)
            {
                return Vector3.zero;
            }

            return offset / distance * (1f - (distance / _separationRadius)) * _separationWeight;
        }
    }
}

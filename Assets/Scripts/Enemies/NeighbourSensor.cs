using System;
using UnityEngine;

namespace ALS.Enemies
{
    public class NeighbourSensor
    {
        private readonly float _radius;
        private readonly LayerMask _mask;
        private readonly Collider[] _hits;
        private readonly Vector3[] _positions;

        public NeighbourSensor(float radius, LayerMask mask, int capacity)
        {
            _radius = radius;
            _mask = mask;
            _hits = new Collider[capacity];
            _positions = new Vector3[capacity];
        }

        public ReadOnlySpan<Vector3> Gather(Vector3 position, Collider self)
        {
            var count = Physics.OverlapSphereNonAlloc(position, _radius, _hits, _mask);
            var found = 0;
            for (var index = 0; index < count; index++)
            {
                if (_hits[index] != self)
                {
                    _positions[found++] = _hits[index].transform.position;
                }
            }

            return new ReadOnlySpan<Vector3>(_positions, 0, found);
        }
    }
}

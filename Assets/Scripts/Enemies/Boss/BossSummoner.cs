using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossSummoner
    {
        private readonly BurrowSpawner _burrows;
        private readonly FlowFieldService _flow;
        private Vector3[] _ring = new Vector3[0];

        internal BossSummoner(BurrowSpawner burrows, FlowFieldService flow)
        {
            _burrows = burrows;
            _flow = flow;
        }

        internal int Summon(Vector3 center, float radius, (StoryEnemyKind Kind, int Count) pack)
        {
            var count = Mathf.Min(pack.Count, _burrows.SpawnCapacity);
            if (_ring.Length != count)
            {
                _ring = new Vector3[count];
            }

            SpawnRing.Fill(_ring, center, radius);
            for (var index = 0; index < count; index++)
            {
                var spot = _flow.IsWalkableAt(_ring[index]) ? _ring[index] : center;
                _burrows.SpawnTrackedAt(spot, pack.Kind);
            }

            return count;
        }
    }
}

using System.Collections.Generic;
using ALS.Enemies;
using UnityEngine;

namespace ALS.Game
{
    public class AlienSight
    {
        private readonly List<Vector3> _places = new List<Vector3>();
        private readonly BurrowSpawner _burrows;

        public AlienSight(BurrowSpawner burrows)
        {
            _burrows = burrows;
        }

        public GhostField Ghosts { get; set; }

        public IReadOnlyList<Vector3> Look()
        {
            _places.Clear();
            if (Ghosts != null)
            {
                Ghosts.CollectInSight(_places);
                return _places;
            }

            var live = _burrows.Live;
            for (var index = 0; index < live.Count; index++)
            {
                if (GhostRules.IsInSight(live[index].GhostState))
                {
                    _places.Add(live[index].transform.position);
                }
            }

            return _places;
        }
    }
}

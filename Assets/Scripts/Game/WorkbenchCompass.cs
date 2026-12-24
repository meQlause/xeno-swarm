using System.Collections.Generic;
using UnityEngine;

namespace ALS.Game
{
    public static class WorkbenchCompass
    {
        public static bool TryFindNearest(IReadOnlyList<Checkpoint> checkpoints, Vector3 from, out Vector3 nearest)
        {
            nearest = default;
            var bestDistance = float.MaxValue;
            for (var index = 0; index < checkpoints.Count; index++)
            {
                var place = checkpoints[index].transform.position;
                var distance = Vector3.ProjectOnPlane(place - from, Vector3.up).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = place;
                }
            }

            return checkpoints.Count > 0;
        }
    }
}

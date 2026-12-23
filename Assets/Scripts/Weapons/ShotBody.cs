using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public static class ShotBody
    {
        public static bool TryAttach(ShotLook look, ISpawner spawner, Transform parent, out Transform body)
        {
            body = null;
            if (look == null || look.Body == null)
            {
                return false;
            }

            body = spawner.Spawn(look.Body).transform;
            body.SetParent(parent, false);
            return true;
        }
    }
}

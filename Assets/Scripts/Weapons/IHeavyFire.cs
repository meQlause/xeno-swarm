using UnityEngine;

namespace ALS.Weapons
{
    public interface IHeavyFire
    {
        void Fire(Vector3 origin, Vector3 aim, Transform shooter);
    }
}

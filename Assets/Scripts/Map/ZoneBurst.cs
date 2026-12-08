using UnityEngine;

namespace ALS.Map
{
    public class ZoneBurst : ShootableHazard
    {
        [SerializeField]
        private ZoneHazard _zone;

        protected override void Trigger(Vector3 center)
        {
            _zone.transform.position = center;
            _zone.Begin();
        }
    }
}

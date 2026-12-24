using UnityEngine;

namespace ALS.Game
{
    public static class GroundProbe
    {
        private const float ProbeHeight = 45f;

        public static Vector3 Settle(Vector3 position)
        {
            var layer = 1 << LayerMask.NameToLayer("Ground");
            var probe = position + (Vector3.up * ProbeHeight);
            if (Physics.Raycast(probe, Vector3.down, out var ground, ProbeHeight * 2f, layer))
            {
                position.y = ground.point.y;
            }

            return position;
        }
    }
}

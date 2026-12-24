using UnityEngine;

namespace ALS.UI
{
    public readonly struct RadarLens
    {
        public RadarLens(Vector3 center, float cameraYaw, float range)
        {
            Center = center;
            CameraYaw = cameraYaw;
            Range = range;
        }

        public Vector3 Center { get; }

        public float CameraYaw { get; }

        public float Range { get; }

        public RadarSample Project(Vector3 target) => RadarMath.Project(Center, target, CameraYaw, Range);
    }
}

using UnityEngine;

namespace ALS.Enemies
{
    public static class SpitFan
    {
        public static void Fill(Vector3[] buffer, Vector3 forward, float totalAngle)
        {
            var count = buffer.Length;
            var step = count > 1 ? totalAngle / (count - 1) : 0f;
            var start = count > 1 ? -totalAngle * 0.5f : 0f;
            for (var index = 0; index < count; index++)
            {
                buffer[index] = Quaternion.AngleAxis(start + (step * index), Vector3.up) * forward;
            }
        }
    }
}

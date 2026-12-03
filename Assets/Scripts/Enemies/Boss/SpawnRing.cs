using UnityEngine;

namespace ALS.Enemies
{
    public static class SpawnRing
    {
        public static void Fill(Vector3[] buffer, Vector3 center, float radius)
        {
            var count = buffer.Length;
            SpitFan.Fill(buffer, Vector3.forward, 360f * (count - 1) / count);
            for (var index = 0; index < count; index++)
            {
                buffer[index] = center + (buffer[index] * radius);
            }
        }
    }
}

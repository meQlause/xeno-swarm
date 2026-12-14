using UnityEngine;

namespace ALS.Editor.Art
{
    public readonly struct UvSurface
    {
        public UvSurface(Vector3[] vertices, Vector2[] uvs, int[] triangles, Vector3 scale)
        {
            Vertices = vertices;
            Uvs = uvs;
            Triangles = triangles;
            Scale = scale;
        }

        public Vector3[] Vertices { get; }
        public Vector2[] Uvs { get; }
        public int[] Triangles { get; }
        public Vector3 Scale { get; }
    }
}

using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct WeaponPart
    {
        public WeaponPart(Mesh mesh, int subMesh, Matrix4x4 place, MaterialPropertyBlock look)
        {
            Mesh = mesh;
            SubMesh = subMesh;
            Place = place;
            Look = look;
        }

        public Mesh Mesh { get; }

        public int SubMesh { get; }

        public Matrix4x4 Place { get; }

        public MaterialPropertyBlock Look { get; }
    }
}

using System;
using UnityEngine;

namespace ALS.Atmosphere
{
    [Serializable]
    public class VegetationPiece
    {
        [SerializeField]
        private Mesh _mesh;

        [SerializeField]
        private Material[] _materials;

        [SerializeField]
        private Matrix4x4 _meshOffset = Matrix4x4.identity;

        [SerializeField]
        private float _drawRadius = 40f;

        public Mesh Mesh => _mesh;

        public Material[] Materials => _materials;

        public Matrix4x4 MeshOffset => _meshOffset;

        public float DrawRadius => _drawRadius;
    }
}

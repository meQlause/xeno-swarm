using ALS.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Enemies
{
    internal sealed class RingFront
    {
        private const float Lift = 0.1f;

        private readonly Vector3[] _vertices = GroundShapes.RingVertices();
        private readonly Mesh _mesh;
        private readonly MeshRenderer _renderer;

        internal RingFront()
        {
            _mesh = GroundShapes.Ring(_vertices);
            _mesh.MarkDynamic();
            var host = new GameObject("RingFront", typeof(MeshFilter), typeof(MeshRenderer));
            _renderer = host.GetComponent<MeshRenderer>();
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            host.GetComponent<MeshFilter>().sharedMesh = _mesh;
            Hide();
        }

        internal void Show(BossArea ring, Material material)
        {
            GroundShapes.FillRing(_vertices, ring.Reach, ring.Width);
            _mesh.SetVertices(_vertices);
            _mesh.RecalculateBounds();
            _renderer.sharedMaterial = material;
            _renderer.transform.position = ring.Origin + (Vector3.up * Lift);
            _renderer.gameObject.SetActive(material != null);
        }

        internal void Hide() => _renderer.gameObject.SetActive(false);
    }
}

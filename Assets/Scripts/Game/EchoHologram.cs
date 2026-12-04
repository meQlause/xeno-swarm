using ALS.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Game
{
    public class EchoHologram
    {
        private static readonly int _fadeId = Shader.PropertyToID("_Fade");
        private static readonly int _isRingId = Shader.PropertyToID("_IsRing");

        private readonly SkinnedMeshRenderer[] _bodies;
        private readonly Mesh[] _meshes;
        private readonly Transform[] _parts;
        private readonly Material _bodyMaterial;
        private readonly Material _ringMaterial;
        private readonly GameObject _root;
        private readonly Transform _ring;
        private HologramSpec _spec;
        private float _elapsed;

        public EchoHologram(SkinnedMeshRenderer[] bodies, Material source)
        {
            _bodies = bodies;
            _bodyMaterial = new Material(source);
            _ringMaterial = new Material(source);
            _ringMaterial.SetFloat(_isRingId, 1f);
            _root = new GameObject("EchoHologram");
            _meshes = new Mesh[bodies.Length];
            _parts = new Transform[bodies.Length];
            for (var index = 0; index < bodies.Length; index++)
            {
                _meshes[index] = new Mesh();
                _meshes[index].MarkDynamic();
                _parts[index] = CreatePart("Body", _meshes[index], _bodyMaterial);
            }

            _ring = CreatePart("Ring", CreateQuad(), _ringMaterial);
            _root.SetActive(false);
        }

        public void Show(Vector3 point, HologramSpec spec)
        {
            _spec = spec;
            _elapsed = 0f;
            for (var index = 0; index < _bodies.Length; index++)
            {
                var source = _bodies[index].transform;
                _bodies[index].BakeMesh(_meshes[index], true);
                _parts[index].SetPositionAndRotation(source.position, source.rotation);
            }

            _ring.position = point + (Vector3.up * 0.03f);
            _ring.localScale = new Vector3(spec.RingSize, 1f, spec.RingSize);
            SetAlpha(0f);
            _root.SetActive(true);
        }

        public void Tick(float deltaTime)
        {
            if (!_root.activeSelf)
            {
                return;
            }

            _elapsed += deltaTime;
            SetAlpha(HologramFade.Alpha(_elapsed, _spec.Seconds, _spec.FadeSeconds));
            if (_elapsed >= _spec.Seconds)
            {
                _root.SetActive(false);
            }
        }

        private static Mesh CreateQuad()
        {
            var quad = new Mesh
            {
                vertices = new[]
                {
                    new Vector3(-0.5f, 0f, -0.5f),
                    new Vector3(-0.5f, 0f, 0.5f),
                    new Vector3(0.5f, 0f, 0.5f),
                    new Vector3(0.5f, 0f, -0.5f),
                },
                uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
            quad.RecalculateBounds();
            return quad;
        }

        private Transform CreatePart(string name, Mesh mesh, Material material)
        {
            var part = new GameObject(name);
            part.transform.SetParent(_root.transform, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return part.transform;
        }

        private void SetAlpha(float alpha)
        {
            _bodyMaterial.SetFloat(_fadeId, alpha);
            _ringMaterial.SetFloat(_fadeId, alpha);
        }
    }
}

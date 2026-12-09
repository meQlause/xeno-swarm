using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Feedback
{
    public class MeleeSlashVfx : MonoBehaviour
    {
        private const int Segments = 12;
        private const float ArcDegrees = 110f;
        private const float InnerRadius = 0.85f;
        private const float OuterRadius = 2.35f;
        private const float HeightOffset = 0.85f;
        private const float DurationSeconds = 0.18f;
        private const float SweepHalfAngle = 22f;

        private static readonly Color _baseColor = new Color(0.75f, 0.94f, 1f, 0.88f);

        private GameObject _arc;
        private MeshRenderer _renderer;
        private Material _material;
        private MaterialPropertyBlock _block;
        private Mesh _mesh;
        private Quaternion _baseRotation;
        private float _elapsed;
        private bool _isPlaying;

        public bool IsPlaying => _isPlaying;

        public void Play(Vector3 origin, Vector3 forward)
        {
            EnsureVisual();
            forward.y = 0f;
            var direction = forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
            _arc.transform.position = origin + (Vector3.up * HeightOffset);
            _baseRotation = Quaternion.LookRotation(direction, Vector3.up);
            _arc.transform.rotation = _baseRotation;
            _elapsed = 0f;
            _isPlaying = true;
            _arc.SetActive(true);
            ApplyFrame(0f);
        }

        public void Tick(float deltaTime)
        {
            if (!_isPlaying)
            {
                return;
            }

            _elapsed += deltaTime;
            if (_elapsed >= DurationSeconds)
            {
                _isPlaying = false;
                _arc.SetActive(false);
                return;
            }

            ApplyFrame(_elapsed / DurationSeconds);
        }

        private static Mesh BuildArcMesh()
        {
            var vertexCount = (Segments + 1) * 2;
            var vertices = new Vector3[vertexCount];
            var uvs = new Vector2[vertexCount];
            var triangles = new int[Segments * 6];
            var halfRadians = ArcDegrees * 0.5f * Mathf.Deg2Rad;
            for (var index = 0; index <= Segments; index++)
            {
                var ratio = index / (float)Segments;
                var angle = Mathf.Lerp(-halfRadians, halfRadians, ratio);
                var sin = Mathf.Sin(angle);
                var cos = Mathf.Cos(angle);
                var taper = Mathf.Sin(ratio * Mathf.PI);
                var radiusOuter = Mathf.Lerp(InnerRadius, OuterRadius, 0.35f + (0.65f * taper));
                var baseIndex = index * 2;
                vertices[baseIndex] = new Vector3(sin * InnerRadius, 0f, cos * InnerRadius);
                vertices[baseIndex + 1] = new Vector3(sin * radiusOuter, 0f, cos * radiusOuter);
                uvs[baseIndex] = new Vector2(ratio, 0f);
                uvs[baseIndex + 1] = new Vector2(ratio, 1f);
                WriteSegmentTriangles(triangles, index, baseIndex);
            }

            var mesh = new Mesh
            {
                vertices = vertices,
                uv = uvs,
                triangles = triangles,
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void WriteSegmentTriangles(int[] triangles, int index, int baseIndex)
        {
            if (index >= Segments)
            {
                return;
            }

            var triIndex = index * 6;
            triangles[triIndex] = baseIndex;
            triangles[triIndex + 1] = baseIndex + 1;
            triangles[triIndex + 2] = baseIndex + 2;
            triangles[triIndex + 3] = baseIndex + 1;
            triangles[triIndex + 4] = baseIndex + 3;
            triangles[triIndex + 5] = baseIndex + 2;
        }

        private void Awake() => EnsureVisual();

        private void Update() => Tick(Time.deltaTime);

        private void OnDestroy()
        {
            VfxPrimitives.SafeDestroy(_mesh);
            VfxPrimitives.SafeDestroy(_material);
            VfxPrimitives.SafeDestroy(_arc);
        }

        private void ApplyFrame(float progress)
        {
            var eased = 1f - ((1f - progress) * (1f - progress));
            var scale = Mathf.Lerp(0.75f, 1.12f, eased);
            _arc.transform.localScale = new Vector3(scale, 1f, scale);
            var sweep = Mathf.Lerp(-SweepHalfAngle, SweepHalfAngle, eased);
            _arc.transform.rotation = _baseRotation * Quaternion.Euler(0f, sweep, 0f);
            var color = _baseColor;
            color.a = _baseColor.a * (1f - (progress * progress));
            VfxPrimitives.SetColor(_renderer, _block, color);
        }

        private void EnsureVisual()
        {
            if (_arc != null)
            {
                return;
            }

            _material = VfxPrimitives.CreateUnlitMaterial();
            _block = new MaterialPropertyBlock();
            _mesh = BuildArcMesh();
            _arc = new GameObject("MeleeSlashArc");
            _arc.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _renderer = _arc.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = _material;
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _arc.SetActive(false);
        }
    }
}

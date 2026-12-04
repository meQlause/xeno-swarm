using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Atmosphere
{
    public class VegetationRenderer : MonoBehaviour
    {
        private const int MaxInstancesPerCall = 500;

        private readonly Plane[] _planes = new Plane[6];
        private readonly VegetationAreaSet _areas = new VegetationAreaSet();

        [SerializeField]
        private VegetationSettings _settings;

        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Transform _focus;

        private Matrix4x4[][] _matrices;
        private RenderParams[][] _renderParams;
        private int[] _counts;
        private int[] _cells = System.Array.Empty<int>();
        private Vector3 _builtFocus;
        private Vector3 _builtCameraPosition;
        private Quaternion _builtCameraRotation;
        private bool _hasBuilt;

        public void Add(TextAsset data)
        {
            if (_areas.Add(data))
            {
                _cells = _cells.Length < _areas.LargestCellCount ? new int[_areas.LargestCellCount] : _cells;
                _hasBuilt = false;
            }
        }

        public void Remove(TextAsset data)
        {
            if (_areas.Remove(data))
            {
                _hasBuilt = false;
            }
        }

        private static RenderParams[] CreateRenderParams(Material[] materials)
        {
            var result = new RenderParams[materials.Length];
            for (var index = 0; index < materials.Length; index++)
            {
                result[index] = new RenderParams(materials[index])
                {
                    shadowCastingMode = ShadowCastingMode.Off,
                    receiveShadows = true,
                };
            }

            return result;
        }

        private void Awake()
        {
            var pieces = _settings.Pieces;
            _counts = new int[pieces.Count];
            _matrices = new Matrix4x4[pieces.Count][];
            _renderParams = new RenderParams[pieces.Count][];
            for (var piece = 0; piece < pieces.Count; piece++)
            {
                _matrices[piece] = new Matrix4x4[_settings.InstanceCapacity];
                _renderParams[piece] = CreateRenderParams(pieces[piece].Materials);
            }
        }

        private void LateUpdate()
        {
            if (NeedsRebuild())
            {
                Rebuild();
            }

            for (var piece = 0; piece < _counts.Length; piece++)
            {
                DrawPiece(piece);
            }
        }

        private bool NeedsRebuild()
        {
            var margin = _settings.CullMargin;
            var cameraTransform = _camera.transform;
            return !_hasBuilt
                || (_focus.position - _builtFocus).sqrMagnitude > margin * margin
                || (cameraTransform.position - _builtCameraPosition).sqrMagnitude > margin * margin
                || Quaternion.Angle(cameraTransform.rotation, _builtCameraRotation)
                    > _settings.RotationThresholdDegrees;
        }

        private void Rebuild()
        {
            _hasBuilt = true;
            _builtFocus = _focus.position;
            _builtCameraPosition = _camera.transform.position;
            _builtCameraRotation = _camera.transform.rotation;
            GeometryUtility.CalculateFrustumPlanes(_camera, _planes);
            for (var piece = 0; piece < _counts.Length; piece++)
            {
                _counts[piece] = CollectPiece(piece);
                UpdateBounds(piece);
            }
        }

        private void UpdateBounds(int piece)
        {
            var radius = _settings.Pieces[piece].DrawRadius;
            var size = new Vector3(radius * 2f, _settings.BoundsHeight, radius * 2f);
            for (var sub = 0; sub < _renderParams[piece].Length; sub++)
            {
                _renderParams[piece][sub].worldBounds = new Bounds(_builtFocus, size);
            }
        }

        private int CollectPiece(int piece)
        {
            var count = 0;
            for (var area = 0; area < _areas.Count; area++)
            {
                count = CollectArea(piece, _areas[area], count);
            }

            return count;
        }

        private int CollectArea(int piece, VegetationData data, int count)
        {
            var focus = new Vector2(_builtFocus.x, _builtFocus.z);
            var cellCount = data.Grid.CollectCells(focus, _settings.Pieces[piece].DrawRadius, _cells);
            for (var index = 0; index < cellCount; index++)
            {
                count = AppendCell(piece, data, (_cells[index], count));
            }

            return count;
        }

        private int AppendCell(int piece, VegetationData data, (int Cell, int Count) target)
        {
            data.GetRange(piece, target.Cell, out var first, out var amount);
            if (amount == 0 || target.Count + amount > _settings.InstanceCapacity || !IsCellVisible(data, target.Cell))
            {
                return target.Count;
            }

            var offset = _settings.Pieces[piece].MeshOffset;
            for (var index = 0; index < amount; index++)
            {
                _matrices[piece][target.Count + index] = data.InstanceMatrix(piece, first + index, offset);
            }

            return target.Count + amount;
        }

        private bool IsCellVisible(VegetationData data, int cell)
        {
            var size = data.Grid.CellSize;
            var minY = data.CellMinY(cell) - _settings.HeightPadding;
            var maxY = data.CellMaxY(cell) + _settings.HeightPadding;
            var min = data.Grid.CellMin(cell);
            var bounds = new Bounds(
                new Vector3(min.x + (size * 0.5f), (minY + maxY) * 0.5f, min.y + (size * 0.5f)),
                new Vector3(size + _settings.CullMargin, maxY - minY, size + _settings.CullMargin)
            );
            return GeometryUtility.TestPlanesAABB(_planes, bounds);
        }

        private void DrawPiece(int piece)
        {
            var mesh = _settings.Pieces[piece].Mesh;
            for (var sub = 0; sub < _renderParams[piece].Length; sub++)
            {
                for (var start = 0; start < _counts[piece]; start += MaxInstancesPerCall)
                {
                    var batch = Mathf.Min(MaxInstancesPerCall, _counts[piece] - start);
                    Graphics.RenderMeshInstanced(_renderParams[piece][sub], mesh, sub, _matrices[piece], batch, start);
                }
            }
        }
    }
}

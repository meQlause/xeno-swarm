using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class HudShape : MaskableGraphic
    {
        private const float PixelsPerUnit = 1.2f;
        private const int CornerCount = 4;

        private static readonly Vector2[] _corners =
        {
            new Vector2(-1f, -1f),
            new Vector2(-1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(1f, -1f),
        };

        private Texture _picture;
        private Vector4 _look;
        private float _margin;
        private VertexHelper _vertices;

        public override Texture mainTexture => _picture != null ? _picture : base.mainTexture;

        public Vector4 Look => _look;

        public static HudShape Create(string name, Transform parent, Material paint, float margin)
        {
            var shape = RuntimeUi.Rect(name, parent).gameObject.AddComponent<HudShape>();
            shape.material = paint;
            shape.raycastTarget = false;
            shape._margin = margin;
            return shape;
        }

        public void SetLook(Vector4 look)
        {
            if (look != _look)
            {
                _look = look;
                SetVerticesDirty();
            }
        }

        public void SetPicture(Texture picture)
        {
            _picture = picture;
            SetMaterialDirty();
        }

        public void SetAlpha(float alpha)
        {
            var tint = color;
            tint.a = alpha;
            color = tint;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (canvas == null)
            {
                return;
            }

            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
            canvas.rootCanvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
        }

        protected override void OnDestroy()
        {
            _vertices?.Dispose();
            base.OnDestroy();
        }

        protected override void UpdateGeometry()
        {
            _vertices ??= new VertexHelper();
            Fill(_vertices);
            _vertices.FillMesh(workerMesh);
            canvasRenderer.SetMesh(workerMesh);
        }

        private void Fill(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            var half = rect.size * 0.5f;
            var reach = half + new Vector2(_margin, _margin);
            var vertex = UIVertex.simpleVert;
            vertex.color = color;
            vertex.uv1 = _look;
            for (var index = 0; index < CornerCount; index++)
            {
                var offset = Vector2.Scale(_corners[index], reach);
                vertex.position = rect.center + offset;
                vertex.uv0 = new Vector4(offset.x, offset.y, half.x, half.y) * PixelsPerUnit;
                mesh.AddVert(vertex);
            }

            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(2, 3, 0);
        }
    }
}

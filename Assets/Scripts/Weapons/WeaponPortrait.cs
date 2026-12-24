using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Weapons
{
    public class WeaponPortrait
    {
        private const float FieldOfView = 24f;
        private const float NearPlane = 0.1f;
        private const float FarPlane = 50f;
        private const float WidthShare = 0.9f;
        private const float HeightRoom = 1.31f;
        private const float RimStrength = 0.6f;
        private const int DepthBits = 16;
        private const int Smoothing = 4;

        private static readonly int _rimId = Shader.PropertyToID("_PortraitRim");
        private static readonly int _eyeId = Shader.PropertyToID("_PortraitEye");

        private readonly CommandBuffer _commands = new CommandBuffer { name = "WeaponPortrait" };
        private readonly RenderTexture _texture;
        private readonly Material _shading;
        private readonly float _aspect;
        private WeaponShape _shape;
        private float _distance;

        public WeaponPortrait(Material shading, int width, int height)
        {
            _shading = shading;
            _aspect = (float)width / height;
            var storage = RenderTextureReadWrite.sRGB;
            _texture = new RenderTexture(width, height, DepthBits, RenderTextureFormat.ARGB32, storage);
            _texture.antiAliasing = Smoothing;
        }

        public Texture Texture => _texture;

        public bool IsLost => !_texture.IsCreated();

        public void Show(WeaponShape shape)
        {
            _shape = shape;
            var half = Mathf.Max(shape.Size.x / _aspect, shape.Size.y * HeightRoom) * 0.5f / WidthShare;
            _distance = (half / Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad)) + (shape.Size.z * 0.5f);
        }

        public void Draw(Vector3 turn, Color rim)
        {
            if (IsLost)
            {
                _texture.Create();
            }

            _commands.Clear();
            _commands.SetRenderTarget(_texture);
            _commands.ClearRenderTarget(true, true, Color.clear);
            var view = Matrix4x4.Translate(new Vector3(0f, 0f, -_distance));
            var lens = Matrix4x4.Perspective(FieldOfView, _aspect, NearPlane, FarPlane);
            _commands.SetViewProjectionMatrices(view, lens);
            _commands.SetGlobalVector(_rimId, rim.linear * RimStrength);
            _commands.SetGlobalVector(_eyeId, new Vector4(0f, 0f, _distance, 1f));
            var pose = Matrix4x4.Rotate(Quaternion.Euler(turn)) * Matrix4x4.Translate(-_shape.Center);
            for (var index = 0; index < _shape.Parts.Count; index++)
            {
                var part = _shape.Parts[index];
                _commands.DrawMesh(part.Mesh, pose * part.Place, _shading, part.SubMesh, 0, part.Look);
            }

            Graphics.ExecuteCommandBuffer(_commands);
        }

        public void Release()
        {
            _commands.Release();
            _texture.Release();
            Object.DestroyImmediate(_texture);
        }
    }
}

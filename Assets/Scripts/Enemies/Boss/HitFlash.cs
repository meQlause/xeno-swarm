using UnityEngine;

namespace ALS.Enemies
{
    public class HitFlash
    {
        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");

        private readonly Renderer _renderer;
        private readonly MaterialPropertyBlock _block;
        private readonly float _seconds;
        private float _remaining;

        public HitFlash(Renderer renderer, Color color, float seconds)
        {
            _renderer = renderer;
            _seconds = seconds;
            _block = new MaterialPropertyBlock();
            _block.SetColor(_baseColorId, color);
        }

        public void Start()
        {
            _remaining = _seconds;
            _renderer.SetPropertyBlock(_block);
        }

        public void Clear()
        {
            _remaining = 0f;
            _renderer.SetPropertyBlock(null);
        }

        public void Tick(float deltaTime)
        {
            if (_remaining <= 0f)
            {
                return;
            }

            _remaining -= deltaTime;
            if (_remaining <= 0f)
            {
                _renderer.SetPropertyBlock(null);
            }
        }
    }
}

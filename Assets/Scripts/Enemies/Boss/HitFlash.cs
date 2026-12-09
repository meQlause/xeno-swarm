using System;
using UnityEngine;

namespace ALS.Enemies
{
    public class HitFlash
    {
        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");

        private readonly MaterialPropertyBlock _block;
        private readonly float _seconds;
        private Renderer[] _renderers;
        private float _remaining;

        public HitFlash(Renderer renderer, Color color, float seconds)
        {
            _renderers = renderer != null ? new[] { renderer } : Array.Empty<Renderer>();
            _seconds = seconds;
            _block = new MaterialPropertyBlock();
            _block.SetColor(_baseColorId, color);
        }

        public void SetRenderers(Renderer[] renderers)
        {
            Clear();
            _renderers = renderers != null && renderers.Length > 0 ? renderers : Array.Empty<Renderer>();
        }

        public void Start()
        {
            _remaining = _seconds;
            ApplyBlock(_block);
        }

        public void Clear()
        {
            _remaining = 0f;
            ApplyBlock(null);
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
                ApplyBlock(null);
            }
        }

        private void ApplyBlock(MaterialPropertyBlock block)
        {
            for (var index = 0; index < _renderers.Length; index++)
            {
                if (_renderers[index] != null)
                {
                    _renderers[index].SetPropertyBlock(block);
                }
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace ALS.Weapons
{
    public sealed class BoltLook
    {
        private const float EmissionBoost = 2.6f;

        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int _colorId = Shader.PropertyToID("_Color");
        private static readonly int _emissionId = Shader.PropertyToID("_EmissionColor");

        private readonly Transform _visual;
        private readonly TrailRenderer _trail;
        private readonly List<Renderer> _renderers = new List<Renderer>();
        private readonly MaterialPropertyBlock _block = new MaterialPropertyBlock();

        private BoltVisualStyle _style = BoltStyleCatalog.For(string.Empty);
        private float _baseHeight;
        private float _elapsed;

        public BoltLook(Transform visual, TrailRenderer trail)
        {
            _visual = visual;
            _trail = trail;
            if (visual != null)
            {
                visual.GetComponentsInChildren(true, _renderers);
            }
        }

        public void Apply(BoltVisualStyle style, Material trail)
        {
            _style = style;
            ApplyRenderers(style.CoreColor);
            ApplyTrail(style, trail);
        }

        public void Reset(float baseHeight)
        {
            _baseHeight = baseHeight;
            _elapsed = 0f;
            SyncTransform();
        }

        public void Step(float deltaTime)
        {
            _elapsed += deltaTime;
            SyncTransform();
        }

        private void SyncTransform()
        {
            if (_visual == null)
            {
                return;
            }

            _visual.localPosition = BoltStyleCatalog.AnimatedOffset(_style, _elapsed, _baseHeight);
            _visual.localRotation = BoltStyleCatalog.AnimatedRotation(_style, _elapsed);
            _visual.localScale = BoltStyleCatalog.AnimatedScale(_style, _elapsed);
        }

        private void ApplyRenderers(Color coreColor)
        {
            var emission = coreColor * EmissionBoost;
            for (var index = 0; index < _renderers.Count; index++)
            {
                var renderer = _renderers[index];
                if (renderer == null || renderer is TrailRenderer)
                {
                    continue;
                }

                renderer.GetPropertyBlock(_block);
                _block.SetColor(_baseColorId, coreColor);
                _block.SetColor(_colorId, coreColor);
                _block.SetColor(_emissionId, emission);
                renderer.SetPropertyBlock(_block);
            }
        }

        private void ApplyTrail(BoltVisualStyle style, Material material)
        {
            if (_trail == null)
            {
                return;
            }

            if (material != null)
            {
                _trail.sharedMaterial = material;
            }

            var fade = new Color(style.TrailColor.r, style.TrailColor.g, style.TrailColor.b, 0f);
            _trail.startColor = style.TrailColor;
            _trail.endColor = fade;
            _trail.widthMultiplier = style.TrailWidth;
            _trail.time = style.TrailTime;
        }
    }
}

using UnityEngine;

namespace ALS.Map
{
    public class GlowPulse : MonoBehaviour
    {
        private static readonly int _emissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField]
        private Renderer[] _renderers;

        [SerializeField]
        private float _speed = 3f;

        [SerializeField]
        [Range(0f, 0.9f)]
        private float _depth = 0.4f;

        private Color[] _baseColors;
        private MaterialPropertyBlock _block;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            _baseColors = new Color[_renderers.Length];
            for (var index = 0; index < _renderers.Length; index++)
            {
                _baseColors[index] = _renderers[index].sharedMaterial.GetColor(_emissionId);
            }
        }

        private void Update()
        {
            var scale = GlowPulseRules.Scale(Time.time, _speed, _depth);
            for (var index = 0; index < _renderers.Length; index++)
            {
                _renderers[index].GetPropertyBlock(_block);
                _block.SetColor(_emissionId, _baseColors[index] * scale);
                _renderers[index].SetPropertyBlock(_block);
            }
        }
    }
}

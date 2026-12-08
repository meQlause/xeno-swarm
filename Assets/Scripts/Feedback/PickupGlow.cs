using UnityEngine;

namespace ALS.Feedback
{
    public class PickupGlow : MonoBehaviour
    {
        private static readonly int _emissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField]
        private Transform _visual;

        [SerializeField]
        private Renderer[] _glowRenderers;

        [SerializeField]
        private PickupGlowSettings _settings = PickupGlowSettings.Default;

        private MaterialPropertyBlock _block;
        private Color[] _baseColors;
        private Vector2 _popDirection;
        private float _popElapsed;
        private float _phase;
        private Vector3 _visualHome;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            _visualHome = _visual.localPosition;
            _baseColors = new Color[_glowRenderers.Length];
            for (var index = 0; index < _glowRenderers.Length; index++)
            {
                var material = _glowRenderers[index].sharedMaterial;
                _baseColors[index] = material.HasColor(_emissionId) ? material.GetColor(_emissionId) : Color.black;
            }
        }

        private void OnEnable()
        {
            _popDirection = Random.insideUnitCircle.normalized;
            _popElapsed = 0f;
            _phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            AdvancePop(Time.deltaTime);
            Animate(Time.time);
        }

        private void AdvancePop(float deltaTime)
        {
            if (_popElapsed >= _settings.PopSeconds)
            {
                return;
            }

            var before = PopArc.Progress(_popElapsed, _settings.PopSeconds);
            _popElapsed += deltaTime;
            var after = PopArc.Progress(_popElapsed, _settings.PopSeconds);
            var reach = (PopArc.Reach(after) - PopArc.Reach(before)) * _settings.PopDistance;
            var lift = PopArc.Height(after, _settings.PopPeak) - PopArc.Height(before, _settings.PopPeak);
            transform.position += new Vector3(_popDirection.x * reach, lift, _popDirection.y * reach);
        }

        private void Animate(float time)
        {
            var bob = Mathf.Sin((time * _settings.BobSpeed) + _phase) * _settings.BobHeight;
            _visual.localPosition = _visualHome + (Vector3.up * bob);
            _visual.Rotate(0f, _settings.SpinDegrees * Time.deltaTime, 0f, Space.Self);
            var scale = 1f + (Mathf.Sin((time * _settings.PulseSpeed) + _phase) * _settings.PulseDepth);
            for (var index = 0; index < _glowRenderers.Length; index++)
            {
                if (_baseColors[index] == Color.black)
                {
                    continue;
                }

                _glowRenderers[index].GetPropertyBlock(_block);
                _block.SetColor(_emissionId, _baseColors[index] * scale);
                _glowRenderers[index].SetPropertyBlock(_block);
            }
        }
    }
}

using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Game
{
    public class PlantMarker
    {
        private static readonly int _colorId = Shader.PropertyToID("_Color");
        private static readonly int _fadeId = Shader.PropertyToID("_Fade");
        private static readonly int _isRingId = Shader.PropertyToID("_IsRing");

        private readonly GameObject _root;
        private readonly Material _material;
        private readonly SkillTuning _tuning;
        private float _elapsed;

        public PlantMarker(Material source, SkillTuning tuning)
        {
            _tuning = tuning;
            _material = new Material(source);
            _material.SetFloat(_isRingId, 1f);
            _material.SetColor(_colorId, tuning.PlantColor);
            _root = new GameObject("PlantMarker");
            _root.AddComponent<MeshFilter>().sharedMesh = GroundQuad.Create();
            var renderer = _root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            _root.SetActive(false);
        }

        public void Plant(Vector3 point)
        {
            _elapsed = 0f;
            _root.transform.position = point + (Vector3.up * 0.03f);
            _material.SetFloat(_fadeId, 1f);
            Resize();
            _root.SetActive(true);
        }

        public void Release()
        {
            _root.SetActive(false);
        }

        public void Tick(float deltaTime)
        {
            if (_root.activeSelf && _elapsed < _tuning.PlantPulseSeconds)
            {
                _elapsed += deltaTime;
                Resize();
            }
        }

        private void Resize()
        {
            var progress = Mathf.Clamp01(_elapsed / _tuning.PlantPulseSeconds);
            var size = Mathf.Lerp(_tuning.PlantPulseSize, _tuning.PlantGlowSize, progress);
            _root.transform.localScale = new Vector3(size, 1f, size);
        }
    }
}

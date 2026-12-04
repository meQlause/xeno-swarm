using UnityEngine;

namespace ALS.Atmosphere
{
    public class FoliageFade : MonoBehaviour
    {
        private static readonly int _focusId = Shader.PropertyToID("_AlsFocus");
        private static readonly int _fadeId = Shader.PropertyToID("_AlsFade");

        [SerializeField]
        private FoliageFadeSettings _settings;

        [SerializeField]
        private Transform _target;

        private void Update()
        {
            var position = _target.position;
            Shader.SetGlobalVector(_focusId, new Vector4(position.x, position.y, position.z, _settings.Radius));
            Shader.SetGlobalVector(_fadeId, new Vector4(_settings.MinHeightAbovePlayer, _settings.Strength, 0f, 0f));
        }
    }
}

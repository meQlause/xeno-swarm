using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Atmosphere
{
    [CreateAssetMenu(menuName = "ALS/Atmosphere/Lighting Profile")]
    public class LightingProfile : ScriptableObject
    {
        [SerializeField]
        private SunSettings _sun = new SunSettings();

        [SerializeField]
        private AmbientSettings _ambient = new AmbientSettings();

        [SerializeField]
        private FogSettings _fog = new FogSettings();

        [SerializeField]
        private FlashlightSettings _flashlight = new FlashlightSettings();

        [SerializeField]
        private WindSettings _wind = new WindSettings();

        [SerializeField]
        private Material _skybox;

        [SerializeField]
        private VolumeProfile _postProcess;

        public SunSettings Sun => _sun;

        public AmbientSettings Ambient => _ambient;

        public FogSettings Fog => _fog;

        public FlashlightSettings Flashlight => _flashlight;

        public WindSettings Wind => _wind;

        public Material Skybox => _skybox;

        public VolumeProfile PostProcess => _postProcess;
    }
}

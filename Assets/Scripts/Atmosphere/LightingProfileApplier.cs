using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Atmosphere
{
    public class LightingProfileApplier : MonoBehaviour
    {
        private static readonly int _windId = Shader.PropertyToID("_AlsWind");

        [SerializeField]
        private LightingProfile _profile;

        [SerializeField]
        private Light _sun;

        [SerializeField]
        private Light _flashlight;

        [SerializeField]
        private Volume _volume;

        [SerializeField]
        private Camera _camera;

        public void Apply(LightingProfile profile)
        {
            ApplySun(profile.Sun);
            ApplyEnvironment(profile);
            ApplyFlashlight(profile.Flashlight);
            _volume.sharedProfile = profile.PostProcess;
            _camera.backgroundColor = profile.Fog.Color;
            Shader.SetGlobalVector(_windId, AtmosphereMath.WindVector(profile.Wind));
        }

        private static void ApplyEnvironment(LightingProfile profile)
        {
            var ambient = profile.Ambient;
            RenderSettings.skybox = profile.Skybox;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ambient.Sky;
            RenderSettings.ambientEquatorColor = ambient.Equator;
            RenderSettings.ambientGroundColor = ambient.Ground;
            var fog = profile.Fog;
            RenderSettings.fog = fog.Enabled;
            RenderSettings.fogColor = fog.Color;
            RenderSettings.fogMode = fog.Mode;
            RenderSettings.fogDensity = fog.Density;
            RenderSettings.fogStartDistance = fog.StartDistance;
            RenderSettings.fogEndDistance = fog.EndDistance;
        }

        private void Awake()
        {
            Apply(_profile);
        }

        private void ApplySun(SunSettings sun)
        {
            _sun.color = sun.Color;
            _sun.intensity = sun.Intensity;
            _sun.transform.rotation = AtmosphereMath.SunRotation(sun.ElevationDegrees, sun.AzimuthDegrees);
        }

        private void ApplyFlashlight(FlashlightSettings settings)
        {
            _flashlight.enabled = settings.Enabled;
            _flashlight.color = settings.Color;
            _flashlight.intensity = settings.Intensity;
            _flashlight.range = settings.Range;
            _flashlight.spotAngle = settings.SpotAngle;
            _flashlight.innerSpotAngle = settings.InnerSpotAngle;
        }
    }
}

using UnityEngine;

namespace ALS.Atmosphere
{
    public class FlickerLight : MonoBehaviour
    {
        [SerializeField]
        private Light _light;

        [SerializeField]
        private float _speed = 7f;

        [SerializeField]
        private float _depth = 0.6f;

        private float _baseIntensity;
        private float _seed;

        private void Awake()
        {
            _baseIntensity = _light.intensity;
            _seed = Random.value * 100f;
        }

        private void Update()
        {
            _light.intensity = _baseIntensity * AtmosphereMath.FlickerFactor(Time.time * _speed, _seed, _depth);
        }
    }
}

using UnityEngine;

namespace ALS.Atmosphere
{
    [CreateAssetMenu(menuName = "ALS/Atmosphere/Foliage Fade Settings", fileName = "FoliageFadeSettings")]
    public class FoliageFadeSettings : ScriptableObject
    {
        [SerializeField]
        private float _radius = 4.5f;

        [SerializeField]
        private float _minHeightAbovePlayer = 2.5f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _strength = 0.75f;

        public float Radius => _radius;

        public float MinHeightAbovePlayer => _minHeightAbovePlayer;

        public float Strength => _strength;
    }
}

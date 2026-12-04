using System.Collections.Generic;
using UnityEngine;

namespace ALS.Atmosphere
{
    [CreateAssetMenu(menuName = "ALS/Atmosphere/Vegetation Settings", fileName = "VegetationSettings")]
    public class VegetationSettings : ScriptableObject
    {
        [SerializeField]
        private List<TextAsset> _areaData = new List<TextAsset>();

        [SerializeField]
        private List<VegetationPiece> _pieces = new List<VegetationPiece>();

        [SerializeField]
        private int _instanceCapacity = 6000;

        [SerializeField]
        private float _cullMargin = 2f;

        [SerializeField]
        private float _heightPadding = 3f;

        [SerializeField]
        private float _rotationThresholdDegrees = 1f;

        [SerializeField]
        private float _boundsHeight = 400f;

        public IReadOnlyList<TextAsset> AreaData => _areaData;

        public IReadOnlyList<VegetationPiece> Pieces => _pieces;

        public int InstanceCapacity => _instanceCapacity;

        public float CullMargin => _cullMargin;

        public float HeightPadding => _heightPadding;

        public float RotationThresholdDegrees => _rotationThresholdDegrees;

        public float BoundsHeight => _boundsHeight;
    }
}

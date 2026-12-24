using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class NarrationBeat
    {
        [SerializeField]
        private string _zone;

        [SerializeField]
        private bool _look;

        [SerializeField]
        private float _worldX;

        [SerializeField]
        private float _worldZ;

        [SerializeField]
        private bool _wait;

        [SerializeField]
        private NarrationEffect _effect;

        [SerializeField]
        private string _film;

        [SerializeField]
        private string[] _lines;

        public string Zone => _zone;

        public bool HasFocus => _look;

        public float FocusX => _worldX;

        public float FocusZ => _worldZ;

        public bool IsDelayed => _wait;

        public NarrationEffect Effect => _effect;

        public string Film => _film;

        public bool HasFilm => !string.IsNullOrEmpty(_film);

        public string[] Lines => _lines ?? Array.Empty<string>();

        public void LookAt(float worldX, float worldZ)
        {
            _look = true;
            _worldX = worldX;
            _worldZ = worldZ;
        }
    }
}
